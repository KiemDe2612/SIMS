using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SIMS.Application.Interfaces;
using SIMS.Domain.Entities;
using SIMS.Persistence.Data;
using SIMS.Persistence.Queries;
using SIMS.Tests.Support;

namespace SIMS.Tests;

[Trait("Category", "Unit")]
public class PagingQueryServiceTests : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly ApplicationDbContext _context;
    private readonly StudentQueryService _students;
    private readonly CourseQueryService _courses;
    private readonly Department _se = new() { Code = "SE", Name = "Software Engineering" };
    private readonly Department _ba = new() { Code = "BA", Name = "Business" };

    public PagingQueryServiceTests()
    {
        _connection.Open();
        _context = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(_connection).Options);
        _context.Database.EnsureCreated();
        _context.Departments.AddRange(_se, _ba);
        _context.SaveChanges();
        _students = new StudentQueryService(_context);
        _courses = new CourseQueryService(_context);
    }

    private void AddStudent(string studentId, string first, string last, Department department, DateTime? dob = null, bool deleted = false)
    {
        var user = new AppUser { UserName = $"{studentId}@t.local", Email = $"{studentId.ToLower()}@t.local", FirstName = first, LastName = last };
        _context.Users.Add(user);
        var student = TestDataBuilder.Student().WithStudentId(studentId).WithUserId(user.Id).InDepartment(department.Id).Build();
        student.DateOfBirth = dob ?? new DateTime(2003, 1, 1);
        student.IsDeleted = deleted;
        _context.Students.Add(student);
        _context.SaveChanges();
    }

    private void AddStudents(int count)
    {
        for (var i = 1; i <= count; i++) AddStudent($"SE{10000 + i}", $"First{i:D2}", $"Last{i:D2}", i % 2 == 0 ? _se : _ba);
    }

    [Fact]
    public async Task GetPageAsync_FirstPage_ReturnsPageSizeItemsAndTotalCount()
    {
        AddStudents(45);

        var page = await _students.GetPageAsync(new StudentListQuery(PageSize: 20));

        page.Items.Should().HaveCount(20);
        page.TotalCount.Should().Be(45);
        page.TotalPages.Should().Be(3);
        page.Items[0].StudentId.Should().Be("SE10001");
    }

    [Fact]
    public async Task GetPageAsync_LastPage_ReturnsRemainingItems()
    {
        AddStudents(45);

        var page = await _students.GetPageAsync(new StudentListQuery(Page: 3, PageSize: 20));

        page.Items.Should().HaveCount(5);
        page.HasNext.Should().BeFalse();
        page.Items.Last().StudentId.Should().Be("SE10045");
    }

    [Fact]
    public async Task GetPageAsync_PageBeyondTheEnd_ReturnsEmptyItemsNotAnError()
    {
        AddStudents(5);

        var page = await _students.GetPageAsync(new StudentListQuery(Page: 99));

        page.Items.Should().BeEmpty();
        page.TotalCount.Should().Be(5);
    }

    [Fact]
    public async Task GetPageAsync_HugePageSize_IsClampedToOneHundred()
    {
        AddStudents(120);

        var page = await _students.GetPageAsync(new StudentListQuery(PageSize: 100000));

        page.PageSize.Should().Be(100);
        page.Items.Should().HaveCount(100);
    }

    [Fact]
    public async Task GetPageAsync_SearchByStudentId_FindsMatchingRows()
    {
        AddStudents(30);

        var page = await _students.GetPageAsync(new StudentListQuery(Search: "10007"));

        page.Items.Should().ContainSingle().Which.StudentId.Should().Be("SE10007");
    }

    [Fact]
    public async Task GetPageAsync_SearchByNameIsCaseInsensitive()
    {
        AddStudent("SE20001", "Minh", "Nguyen", _se);
        AddStudent("SE20002", "Lan", "Tran", _se);

        var page = await _students.GetPageAsync(new StudentListQuery(Search: "nGUyen"));

        page.Items.Should().ContainSingle().Which.StudentId.Should().Be("SE20001");
    }

    [Fact]
    public async Task GetPageAsync_SearchByEmailPrefix_MatchesStartOnly()
    {
        AddStudent("SE20001", "A", "B", _se);

        (await _students.GetPageAsync(new StudentListQuery(Search: "se2000"))).TotalCount.Should().Be(1);
        (await _students.GetPageAsync(new StudentListQuery(Search: "t.local"))).TotalCount.Should().Be(0, "e-mail search is a prefix search");
    }

    [Fact]
    public async Task GetPageAsync_SearchWithPercentSign_IsTreatedAsLiteralText()
    {
        AddStudents(5);

        var page = await _students.GetPageAsync(new StudentListQuery(Search: "%"));

        page.TotalCount.Should().Be(0);
    }

    [Fact]
    public async Task GetPageAsync_DepartmentFilter_ReturnsOnlyThatDepartment()
    {
        AddStudents(10);

        var page = await _students.GetPageAsync(new StudentListQuery(DepartmentId: _se.Id));

        page.TotalCount.Should().Be(5);
        page.Items.Should().OnlyContain(s => s.DepartmentName == "Software Engineering");
    }

    [Theory]
    [InlineData("id", "SE10001")]
    [InlineData("id_desc", "SE10010")]
    [InlineData("name", "First01")]
    [InlineData("name_desc", "First10")]
    [InlineData("dob", "SE10010")]
    [InlineData("dob_desc", "SE10001")]
    public async Task GetPageAsync_Sort_OrdersRows(string sort, string expectedFirst)
    {
        for (var i = 1; i <= 10; i++)
            AddStudent($"SE{10000 + i}", $"First{i:D2}", "Last", _se, dob: new DateTime(2003, 1, 1).AddDays(-i));

        var page = await _students.GetPageAsync(new StudentListQuery(Sort: sort));

        var first = page.Items[0];
        (first.StudentId == expectedFirst || first.FirstName == expectedFirst).Should().BeTrue($"sort '{sort}' should start with {expectedFirst}");
    }

    [Fact]
    public async Task GetPageAsync_UnknownSortKey_FallsBackToStudentIdOrder()
    {
        AddStudents(3);

        var page = await _students.GetPageAsync(new StudentListQuery(Sort: "'; DROP TABLE Students;--"));

        page.Items.Select(s => s.StudentId).Should().BeInAscendingOrder();
    }

    [Fact]
    public async Task GetPageAsync_SoftDeletedStudents_AreExcludedFromRowsAndCount()
    {
        AddStudent("SE30001", "A", "B", _se);
        AddStudent("SE30002", "C", "D", _se, deleted: true);

        var page = await _students.GetPageAsync(new StudentListQuery());

        page.TotalCount.Should().Be(1);
        page.Items.Should().ContainSingle().Which.StudentId.Should().Be("SE30001");
    }

    [Fact]
    public async Task GetPageAsync_StudentWithoutAccount_StillAppearsWithEmptyName()
    {
        _context.Students.Add(TestDataBuilder.Student().WithStudentId("SE40001").InDepartment(_se.Id).WithUserId(null!).Build());
        _context.SaveChanges();

        var page = await _students.GetPageAsync(new StudentListQuery(Search: "SE40001"));

        page.Items.Should().ContainSingle().Which.FirstName.Should().BeEmpty();
    }

    [Fact]
    public async Task CourseGetPageAsync_SearchSortAndPaging_Work()
    {
        for (var i = 1; i <= 25; i++)
            _context.Courses.Add(TestDataBuilder.Course().WithCode($"CS{100 + i}").WithCredits(1 + i % 5).InDepartment(i % 2 == 0 ? _se.Id : _ba.Id).Build());
        _context.SaveChanges();

        var all = await _courses.GetPageAsync(new CourseListQuery(PageSize: 10, Page: 3));
        var search = await _courses.GetPageAsync(new CourseListQuery(Search: "cs110"));
        var byCredits = await _courses.GetPageAsync(new CourseListQuery(Sort: "credits_desc", PageSize: 5));
        var filtered = await _courses.GetPageAsync(new CourseListQuery(DepartmentId: _se.Id));

        all.Items.Should().HaveCount(5);
        all.TotalCount.Should().Be(25);
        search.Items.Should().ContainSingle().Which.Code.Should().Be("CS110");
        byCredits.Items.Select(c => c.Credits).Should().BeInDescendingOrder();
        filtered.TotalCount.Should().Be(12);
    }

    [Fact]
    public async Task CourseGetPageAsync_ShowsAssignmentStatus()
    {
        var faculty = new Faculty { UserId = null!, FacultyId = "F1", Title = "Dr", DepartmentId = _se.Id };
        _context.Faculties.Add(faculty);
        _context.Courses.Add(TestDataBuilder.Course().WithCode("AA100").InDepartment(_se.Id).TaughtBy(faculty.Id).Build());
        _context.Courses.Add(TestDataBuilder.Course().WithCode("AA200").InDepartment(_se.Id).Build());
        _context.SaveChanges();

        var page = await _courses.GetPageAsync(new CourseListQuery());

        page.Items.Select(c => c.AssignedFacultyName).Should().Equal("Assigned", "Unassigned");
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}
