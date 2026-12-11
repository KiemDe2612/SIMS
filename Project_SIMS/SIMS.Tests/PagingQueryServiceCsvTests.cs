using FluentAssertions;
using Moq;
using SIMS.Application.DTOs;
using SIMS.Application.Interfaces;
using SIMS.Application.Services.Queries;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;
using SIMS.Infrastructure.Repositories;

namespace SIMS.Tests;

/// <summary>
/// The list queries used in CSV mode. Students, courses and departments are stored in CSV files in a temporary
/// directory; Identity users stay in SQL Server in the application, so they come from a fallback unit of work.
/// </summary>
[Trait("Category", "Unit")]
public class PagingQueryServiceCsvTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "sims-query-" + Guid.NewGuid().ToString("N"));
    private readonly CsvUnitOfWork _unitOfWork;
    private readonly List<AppUser> _users = new();
    private readonly Department _se = new() { Code = "SE", Name = "Software Engineering" };
    private readonly Department _ba = new() { Code = "BA", Name = "Business" };
    private readonly RepositoryStudentQueryService _students;
    private readonly RepositoryCourseQueryService _courses;

    public PagingQueryServiceCsvTests()
    {
        var users = new Mock<IGenericRepository<AppUser>>();
        users.Setup(r => r.GetAllAsync()).ReturnsAsync(() => _users.ToList());
        var fallback = new Mock<IUnitOfWork>();
        fallback.Setup(u => u.Repository<AppUser>()).Returns(users.Object);

        _unitOfWork = new CsvUnitOfWork(new CsvRepositoryFactory(_directory), fallback.Object);
        _unitOfWork.Repository<Department>().AddRangeAsync(new[] { _se, _ba }).GetAwaiter().GetResult();
        _students = new RepositoryStudentQueryService(_unitOfWork);
        _courses = new RepositoryCourseQueryService(_unitOfWork);
    }

    public void Dispose()
    {
        _unitOfWork.Dispose();
        if (Directory.Exists(_directory)) Directory.Delete(_directory, recursive: true);
    }

    private async Task<Student> AddStudentAsync(string studentId, string first, string last, Department? department = null,
        DateTime? dateOfBirth = null, bool deleted = false)
    {
        var user = new AppUser { FirstName = first, LastName = last, Email = $"{studentId.ToLowerInvariant()}@t.local" };
        _users.Add(user);
        var student = new Student
        {
            StudentId = studentId,
            UserId = user.Id,
            DepartmentId = (department ?? _se).Id,
            DateOfBirth = dateOfBirth ?? new DateTime(2003, 1, 1),
            IsDeleted = deleted
        };
        await _unitOfWork.Repository<Student>().AddAsync(student);
        return student;
    }

    private async Task AddStudentsAsync(int count)
    {
        for (var i = 1; i <= count; i++) await AddStudentAsync($"SE{10000 + i}", $"First{i:D2}", $"Last{i:D2}");
    }

    /// <summary>Three students whose ID, name and date of birth each give a different order.</summary>
    private async Task AddSortableStudentsAsync()
    {
        await AddStudentAsync("SE1", "Binh", "Tran", dateOfBirth: new DateTime(2004, 1, 1));
        await AddStudentAsync("SE2", "Chi", "Le", dateOfBirth: new DateTime(2002, 1, 1));
        await AddStudentAsync("SE3", "An", "Pham", dateOfBirth: new DateTime(2003, 1, 1));
    }

    private async Task AddCourseAsync(string code, string title, int credits = 3, Department? department = null,
        Guid? facultyId = null, bool deleted = false) =>
        await _unitOfWork.Repository<Course>().AddAsync(new Course
        {
            Code = code,
            Title = title,
            Credits = credits,
            DepartmentId = (department ?? _se).Id,
            AssignedFacultyId = facultyId,
            IsDeleted = deleted
        });

    // ---- students --------------------------------------------------------------------------

    [Theory]
    [InlineData(1, "SE10001", "SE10020", 20)]
    [InlineData(2, "SE10021", "SE10040", 20)]
    [InlineData(3, "SE10041", "SE10045", 5)]
    public async Task Students_Paging_ReturnsTheRequestedSlice(int page, string first, string last, int count)
    {
        await AddStudentsAsync(45);

        var result = await _students.GetPageAsync(new StudentListQuery(Page: page, PageSize: 20));

        result.Items.Should().HaveCount(count);
        result.Items[0].StudentId.Should().Be(first);
        result.Items[^1].StudentId.Should().Be(last);
        result.TotalCount.Should().Be(45);
        result.TotalPages.Should().Be(3);
    }

    [Fact]
    public async Task Students_PageBeyondTheEnd_IsEmptyButKeepsTheTotal()
    {
        await AddStudentsAsync(5);

        var result = await _students.GetPageAsync(new StudentListQuery(Page: 9, PageSize: 20));

        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(5);
        result.TotalPages.Should().Be(1);
        result.HasNext.Should().BeFalse();
    }

    [Fact]
    public async Task Students_NoData_ReturnsAnEmptyPage()
    {
        var result = await _students.GetPageAsync(new StudentListQuery());

        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);
    }

    [Theory]
    [InlineData("se2", "SE2")]
    [InlineData("  chi ", "SE2")]
    [InlineData("PHAM", "SE3")]
    [InlineData("se1@t", "SE1")]
    public async Task Students_Search_MatchesIdNameOrEmail(string search, string expected)
    {
        await AddSortableStudentsAsync();

        var result = await _students.GetPageAsync(new StudentListQuery(search));

        result.Items.Select(s => s.StudentId).Should().Equal(expected);
        result.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task Students_SearchWithoutMatch_ReturnsAnEmptyPage()
    {
        await AddSortableStudentsAsync();

        var result = await _students.GetPageAsync(new StudentListQuery("nobody"));

        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
    }

    [Theory]
    [InlineData(null, "SE1,SE2,SE3")]
    [InlineData("unknown", "SE1,SE2,SE3")]
    [InlineData(ListSort.IdDesc, "SE3,SE2,SE1")]
    [InlineData(ListSort.Name, "SE3,SE1,SE2")]
    [InlineData(ListSort.NameDesc, "SE2,SE1,SE3")]
    [InlineData(ListSort.DateOfBirth, "SE2,SE3,SE1")]
    [InlineData(ListSort.DateOfBirthDesc, "SE1,SE3,SE2")]
    public async Task Students_Sort_OrdersTheRows(string? sort, string expected)
    {
        await AddSortableStudentsAsync();

        var result = await _students.GetPageAsync(new StudentListQuery(Sort: sort));

        result.Items.Select(s => s.StudentId).Should().Equal(expected.Split(','));
    }

    [Fact]
    public async Task Students_DepartmentFilter_KeepsOnlyThatDepartment()
    {
        await AddStudentAsync("SE1", "An", "Le", _se);
        await AddStudentAsync("BA1", "Binh", "Le", _ba);

        var result = await _students.GetPageAsync(new StudentListQuery(DepartmentId: _ba.Id));

        result.Items.Should().ContainSingle().Which.DepartmentName.Should().Be("Business");
        result.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task Students_SoftDeletedRows_AreHiddenAndNotCounted()
    {
        await AddStudentAsync("SE1", "An", "Le");
        await AddStudentAsync("SE2", "Binh", "Le", deleted: true);

        var result = await _students.GetPageAsync(new StudentListQuery("Le"));

        result.Items.Select(s => s.StudentId).Should().Equal("SE1");
        result.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task Students_WithoutUserOrDepartment_AreStillListed()
    {
        await _unitOfWork.Repository<Student>().AddAsync(new Student { StudentId = "SE9", UserId = "missing", DepartmentId = Guid.NewGuid() });

        var result = await _students.GetPageAsync(new StudentListQuery(Sort: ListSort.Name));

        var student = result.Items.Should().ContainSingle().Subject;
        student.FirstName.Should().BeEmpty();
        student.Email.Should().BeEmpty();
        student.DepartmentName.Should().Be("N/A");
    }

    // ---- courses ---------------------------------------------------------------------------

    private async Task AddSortableCoursesAsync()
    {
        await AddCourseAsync("C1", "Databases", credits: 4);
        await AddCourseAsync("C2", "Networks", credits: 2);
        await AddCourseAsync("C3", "Algorithms", credits: 3);
    }

    [Fact]
    public async Task Courses_Paging_ReturnsTheRequestedSlice()
    {
        for (var i = 1; i <= 25; i++) await AddCourseAsync($"C{i:D2}", $"Course {i:D2}");

        var result = await _courses.GetPageAsync(new CourseListQuery(Page: 3, PageSize: 10));

        result.Items.Select(c => c.Code).Should().Equal("C21", "C22", "C23", "C24", "C25");
        result.TotalCount.Should().Be(25);
        result.TotalPages.Should().Be(3);
    }

    [Fact]
    public async Task Courses_PageBeyondTheEnd_IsEmptyButKeepsTheTotal()
    {
        await AddSortableCoursesAsync();

        var result = await _courses.GetPageAsync(new CourseListQuery(Page: 4, PageSize: 10));

        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(3);
    }

    [Theory]
    [InlineData("c2", "C2")]
    [InlineData(" algo ", "C3")]
    public async Task Courses_Search_MatchesCodeOrTitle(string search, string expected)
    {
        await AddSortableCoursesAsync();

        var result = await _courses.GetPageAsync(new CourseListQuery(search));

        result.Items.Select(c => c.Code).Should().Equal(expected);
    }

    [Fact]
    public async Task Courses_SearchWithoutMatch_ReturnsAnEmptyPage()
    {
        await AddSortableCoursesAsync();

        var result = await _courses.GetPageAsync(new CourseListQuery("nothing"));

        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);
    }

    [Theory]
    [InlineData(null, "C1,C2,C3")]
    [InlineData(ListSort.CodeDesc, "C3,C2,C1")]
    [InlineData(ListSort.Title, "C3,C1,C2")]
    [InlineData(ListSort.TitleDesc, "C2,C1,C3")]
    [InlineData(ListSort.Credits, "C2,C3,C1")]
    [InlineData(ListSort.CreditsDesc, "C1,C3,C2")]
    public async Task Courses_Sort_OrdersTheRows(string? sort, string expected)
    {
        await AddSortableCoursesAsync();

        var result = await _courses.GetPageAsync(new CourseListQuery(Sort: sort));

        result.Items.Select(c => c.Code).Should().Equal(expected.Split(','));
    }

    [Fact]
    public async Task Courses_DepartmentFilter_AndFacultyLabel()
    {
        await AddCourseAsync("SE101", "Programming", department: _se);
        await AddCourseAsync("BA101", "Management", department: _ba, facultyId: Guid.NewGuid());
        await AddCourseAsync("BA102", "Marketing", department: _ba);

        var result = await _courses.GetPageAsync(new CourseListQuery(DepartmentId: _ba.Id));

        result.Items.Select(c => c.AssignedFacultyName).Should().Equal("Assigned", "Unassigned");
        result.Items.Should().OnlyContain(c => c.DepartmentName == "Business");
    }

    [Fact]
    public async Task Courses_SoftDeletedRows_AreHiddenAndNotCounted()
    {
        await AddCourseAsync("C1", "Databases");
        await AddCourseAsync("C2", "Old course", deleted: true);

        var result = await _courses.GetPageAsync(new CourseListQuery());

        result.Items.Select(c => c.Code).Should().Equal("C1");
        result.TotalCount.Should().Be(1);
    }
}
