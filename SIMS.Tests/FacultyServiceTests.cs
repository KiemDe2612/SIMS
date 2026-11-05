using System.Linq.Expressions;
using FluentAssertions;
using Moq;
using SIMS.Application.DTOs;
using SIMS.Application.Services;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;

namespace SIMS.Tests;

public class FacultyServiceTests
{
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IGenericRepository<Enrollment>> _enrollments = new();
    private readonly Mock<IGenericRepository<Faculty>> _faculties = new();
    private readonly Mock<IGenericRepository<Course>> _courses = new();
    private readonly Mock<IGenericRepository<Student>> _students = new();
    private readonly Mock<IGenericRepository<AppUser>> _users = new();

    public FacultyServiceTests()
    {
        _uow.Setup(u => u.Repository<Enrollment>()).Returns(_enrollments.Object);
        _uow.Setup(u => u.Repository<Faculty>()).Returns(_faculties.Object);
        _uow.Setup(u => u.Repository<Course>()).Returns(_courses.Object);
        _uow.Setup(u => u.Repository<Student>()).Returns(_students.Object);
        _uow.Setup(u => u.Repository<AppUser>()).Returns(_users.Object);
        _uow.Setup(u => u.CompleteAsync()).ReturnsAsync(1);
    }

    private static void SetupFind<T>(Mock<IGenericRepository<T>> repo, params T[] data) where T : class =>
        repo.Setup(r => r.FindAsync(It.IsAny<Expression<Func<T, bool>>>()))
            .Returns((Expression<Func<T, bool>> p) =>
                Task.FromResult<IEnumerable<T>>(data.Where(p.Compile()).ToList()));

    [Fact]
    public async Task UpdateGrades_ForeignEnrollmentId_DoesNotPersistAndReturnsFalse()
    {
        var courseId = Guid.NewGuid();
        var foreignCourseId = Guid.NewGuid();
        var foreignEnrollmentId = Guid.NewGuid();

        var foreignEnrollment = new Enrollment
        {
            CourseId = foreignCourseId,
            Grade = null
        };
        typeof(BaseEntity).GetProperty("Id")!.SetValue(foreignEnrollment, foreignEnrollmentId);

        _enrollments.Setup(r => r.GetByIdAsync(foreignEnrollmentId)).ReturnsAsync(foreignEnrollment);

        var service = new FacultyService(_uow.Object);
        var updates = new[]
        {
            new CourseGradeUpdateDto { EnrollmentId = foreignEnrollmentId, Grade = 8.0 }
        };

        var result = await service.UpdateGradesAsync(courseId, updates);

        result.Should().BeFalse();
        _enrollments.Verify(r => r.Update(It.IsAny<Enrollment>()), Times.Never);
        _uow.Verify(u => u.CompleteAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateGrades_UnknownEnrollmentId_DoesNotPersistAndReturnsFalse()
    {
        var courseId = Guid.NewGuid();
        var unknownId = Guid.NewGuid();

        _enrollments.Setup(r => r.GetByIdAsync(unknownId)).ReturnsAsync((Enrollment?)null);

        var service = new FacultyService(_uow.Object);
        var updates = new[]
        {
            new CourseGradeUpdateDto { EnrollmentId = unknownId, Grade = 7.5 }
        };

        var result = await service.UpdateGradesAsync(courseId, updates);

        result.Should().BeFalse();
        _enrollments.Verify(r => r.Update(It.IsAny<Enrollment>()), Times.Never);
        _uow.Verify(u => u.CompleteAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateGrades_AllValidEnrollments_UpdatesAndCompletesOnce()
    {
        var courseId = Guid.NewGuid();
        var enrollmentId1 = Guid.NewGuid();
        var enrollmentId2 = Guid.NewGuid();

        var e1 = new Enrollment { CourseId = courseId, Grade = 5.0 };
        typeof(BaseEntity).GetProperty("Id")!.SetValue(e1, enrollmentId1);
        var e2 = new Enrollment { CourseId = courseId, Grade = 6.0 };
        typeof(BaseEntity).GetProperty("Id")!.SetValue(e2, enrollmentId2);

        _enrollments.Setup(r => r.GetByIdAsync(enrollmentId1)).ReturnsAsync(e1);
        _enrollments.Setup(r => r.GetByIdAsync(enrollmentId2)).ReturnsAsync(e2);

        var service = new FacultyService(_uow.Object);
        var updates = new[]
        {
            new CourseGradeUpdateDto { EnrollmentId = enrollmentId1, Grade = 8.5 },
            new CourseGradeUpdateDto { EnrollmentId = enrollmentId2, Grade = 9.0 }
        };

        var result = await service.UpdateGradesAsync(courseId, updates);

        result.Should().BeTrue();
        e1.Grade.Should().Be(8.5);
        e2.Grade.Should().Be(9.0);
        _enrollments.Verify(r => r.Update(e1), Times.Once);
        _enrollments.Verify(r => r.Update(e2), Times.Once);
        _uow.Verify(u => u.CompleteAsync(), Times.Once);
    }

    [Fact]
    public async Task IsFacultyAssignedToCourse_UnassignedFaculty_ReturnsFalse()
    {
        var userId = "faculty-1";
        var faculty = new Faculty { UserId = userId };
        SetupFind(_faculties, faculty);

        var courseId = Guid.NewGuid();
        var course = new Course { AssignedFacultyId = Guid.NewGuid() }; // Assigned to another faculty
        _courses.Setup(c => c.GetByIdAsync(courseId)).ReturnsAsync(course);

        var service = new FacultyService(_uow.Object);
        var result = await service.IsFacultyAssignedToCourseAsync(userId, courseId);

        result.Should().BeFalse();
    }

    [Fact]
    public async Task IsFacultyAssignedToCourse_AssignedFaculty_ReturnsTrue()
    {
        var userId = "faculty-1";
        var faculty = new Faculty { UserId = userId };
        SetupFind(_faculties, faculty);

        var courseId = Guid.NewGuid();
        var course = new Course { AssignedFacultyId = faculty.Id }; // Assigned to this faculty
        _courses.Setup(c => c.GetByIdAsync(courseId)).ReturnsAsync(course);

        var service = new FacultyService(_uow.Object);
        var result = await service.IsFacultyAssignedToCourseAsync(userId, courseId);

        result.Should().BeTrue();
    }

    [Fact]
    public async Task GetCourseGrades_MapsRealStudentNameFromAppUser()
    {
        var courseId = Guid.NewGuid();
        var studentId = Guid.NewGuid();
        var userId = "user-student-1";

        var enrollment = new Enrollment
        {
            CourseId = courseId,
            StudentId = studentId,
            Grade = 8.5
        };
        SetupFind(_enrollments, enrollment);

        var student = new Student
        {
            StudentId = "SE12345",
            UserId = userId
        };
        typeof(BaseEntity).GetProperty("Id")!.SetValue(student, studentId);
        SetupFind(_students, student);

        var user = new AppUser
        {
            Id = userId,
            FirstName = "Tran Thi",
            LastName = "Mai"
        };
        SetupFind(_users, user);

        var service = new FacultyService(_uow.Object);
        var grades = (await service.GetCourseGradesAsync(courseId)).ToList();

        grades.Should().HaveCount(1);
        grades[0].StudentName.Should().Be("Tran Thi Mai");
        grades[0].StudentName.Should().NotBe("Student SE12345");
        grades[0].StudentCode.Should().Be("SE12345");
    }

    [Theory]
    [InlineData(10.1)]
    [InlineData(-1.0)]
    public async Task UpdateGrades_InvalidGradeRange_ThrowsArgumentOutOfRangeException(double invalidGrade)
    {
        var courseId = Guid.NewGuid();
        var service = new FacultyService(_uow.Object);
        var updates = new[]
        {
            new CourseGradeUpdateDto { EnrollmentId = Guid.NewGuid(), Grade = invalidGrade }
        };

        var act = () => service.UpdateGradesAsync(courseId, updates);

        await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
        _enrollments.Verify(r => r.Update(It.IsAny<Enrollment>()), Times.Never);
        _uow.Verify(u => u.CompleteAsync(), Times.Never);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(10.0)]
    [InlineData(null)]
    public async Task UpdateGrades_ValidGrades_AreAccepted(double? validGrade)
    {
        var courseId = Guid.NewGuid();
        var enrollmentId = Guid.NewGuid();
        var enrollment = new Enrollment { CourseId = courseId, Grade = 5.0 };
        typeof(BaseEntity).GetProperty("Id")!.SetValue(enrollment, enrollmentId);
        _enrollments.Setup(r => r.GetByIdAsync(enrollmentId)).ReturnsAsync(enrollment);

        var service = new FacultyService(_uow.Object);
        var updates = new[]
        {
            new CourseGradeUpdateDto { EnrollmentId = enrollmentId, Grade = validGrade }
        };

        var result = await service.UpdateGradesAsync(courseId, updates);

        result.Should().BeTrue();
        enrollment.Grade.Should().Be(validGrade);
        _enrollments.Verify(r => r.Update(enrollment), Times.Once);
        _uow.Verify(u => u.CompleteAsync(), Times.Once);
    }
}
