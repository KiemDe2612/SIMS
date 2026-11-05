using System.Linq.Expressions;
using FluentAssertions;
using Moq;
using SIMS.Application.Services;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;

namespace SIMS.Tests;

public class StudentPortalProfileTests
{
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IGenericRepository<Student>> _students = new();
    private readonly Mock<IGenericRepository<Department>> _departments = new();
    private readonly Mock<IGenericRepository<AppUser>> _users = new();

    public StudentPortalProfileTests()
    {
        _uow.Setup(u => u.Repository<Student>()).Returns(_students.Object);
        _uow.Setup(u => u.Repository<Department>()).Returns(_departments.Object);
        _uow.Setup(u => u.Repository<AppUser>()).Returns(_users.Object);
    }

    private static void SetupFind<T>(Mock<IGenericRepository<T>> repo, params T[] data) where T : class =>
        repo.Setup(r => r.FindAsync(It.IsAny<Expression<Func<T, bool>>>()))
            .Returns((Expression<Func<T, bool>> p) =>
                Task.FromResult<IEnumerable<T>>(data.Where(p.Compile()).ToList()));

    [Fact]
    public async Task GetMyProfile_MapsRealFullNameAndEmailFromAppUser()
    {
        var userId = "student-user-1";
        var deptId = Guid.NewGuid();

        var student = new Student
        {
            StudentId = "SE99999",
            UserId = userId,
            DepartmentId = deptId,
            DateOfBirth = new DateTime(2002, 5, 20),
            Address = "123 Main St"
        };
        SetupFind(_students, student);

        var department = new Department
        {
            Name = "Software Engineering"
        };
        _departments.Setup(d => d.GetByIdAsync(deptId)).ReturnsAsync(department);

        var appUser = new AppUser
        {
            Id = userId,
            FirstName = "Nguyen Van",
            LastName = "An",
            Email = "annv@sims.com"
        };
        SetupFind(_users, appUser);

        var service = new StudentPortalService(_uow.Object);
        var profile = await service.GetMyProfileAsync(userId);

        profile.Should().NotBeNull();
        profile!.StudentId.Should().Be("SE99999");
        profile.FullName.Should().Be("Nguyen Van An");
        profile.FullName.Should().NotBe("Name is mapped in Controller");
        profile.Email.Should().Be("annv@sims.com");
        profile.Email.Should().NotBe("Email is mapped in Controller");
        profile.DepartmentName.Should().Be("Software Engineering");
    }

    [Fact]
    public async Task GetMyProfile_StudentNotFound_ReturnsNull()
    {
        SetupFind<Student>(_students);

        var service = new StudentPortalService(_uow.Object);
        var profile = await service.GetMyProfileAsync("unknown-user");

        profile.Should().BeNull();
    }
}
