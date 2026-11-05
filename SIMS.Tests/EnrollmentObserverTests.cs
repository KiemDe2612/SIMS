using System.Linq.Expressions;
using FluentAssertions;
using Moq;
using SIMS.Application.Interfaces;
using SIMS.Application.Observers;
using SIMS.Application.Services;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;

namespace SIMS.Tests;

public class EnrollmentObserverTests
{
    private const string UserId = "observer-user";

    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IGenericRepository<Student>> _students = new();
    private readonly Mock<IGenericRepository<Semester>> _semesters = new();
    private readonly Mock<IGenericRepository<Enrollment>> _enrollments = new();
    private readonly Mock<IGenericRepository<Course>> _courses = new();
    private readonly Mock<IGenericRepository<AuditLog>> _auditLogs = new();

    public EnrollmentObserverTests()
    {
        _uow.Setup(u => u.Repository<Student>()).Returns(_students.Object);
        _uow.Setup(u => u.Repository<Semester>()).Returns(_semesters.Object);
        _uow.Setup(u => u.Repository<Enrollment>()).Returns(_enrollments.Object);
        _uow.Setup(u => u.Repository<Course>()).Returns(_courses.Object);
        _uow.Setup(u => u.Repository<AuditLog>()).Returns(_auditLogs.Object);
        _uow.Setup(u => u.CompleteAsync()).ReturnsAsync(1);
    }

    private static void SetupFind<T>(Mock<IGenericRepository<T>> repo, params T[] data) where T : class =>
        repo.Setup(r => r.FindAsync(It.IsAny<Expression<Func<T, bool>>>()))
            .Returns((Expression<Func<T, bool>> p) =>
                Task.FromResult<IEnumerable<T>>(data.Where(p.Compile()).ToList()));

    [Fact]
    public async Task EnrollInCourseAsync_WhenSucceeds_NotifiesObserverExactlyOnce()
    {
        var student = new Student { UserId = UserId };
        var semester = new Semester { IsActive = true };
        var courseId = Guid.NewGuid();

        SetupFind(_students, student);
        SetupFind(_semesters, semester);
        SetupFind<Enrollment>(_enrollments);
        _courses.Setup(c => c.GetByIdAsync(courseId)).ReturnsAsync(new Course());

        var observerMock = new Mock<IEnrollmentObserver>();
        var subject = new EnrollmentSubject();
        subject.Attach(observerMock.Object);

        var service = new StudentPortalService(_uow.Object, subject);
        var result = await service.EnrollInCourseAsync(UserId, courseId);

        result.Should().BeTrue();
        observerMock.Verify(o => o.OnEnrolled(It.Is<Enrollment>(e => e.CourseId == courseId && e.StudentId == student.Id)), Times.Once);
    }

    [Fact]
    public async Task EnrollInCourseAsync_WhenFails_DoesNotNotifyObserver()
    {
        var student = new Student { UserId = UserId };
        var semester = new Semester { IsActive = true };
        var courseId = Guid.NewGuid();

        SetupFind(_students, student);
        SetupFind(_semesters, semester);
        // Already enrolled -> fails
        SetupFind(_enrollments, new Enrollment { StudentId = student.Id, CourseId = courseId, SemesterId = semester.Id });

        var observerMock = new Mock<IEnrollmentObserver>();
        var subject = new EnrollmentSubject();
        subject.Attach(observerMock.Object);

        var service = new StudentPortalService(_uow.Object, subject);
        var result = await service.EnrollInCourseAsync(UserId, courseId);

        result.Should().BeFalse();
        observerMock.Verify(o => o.OnEnrolled(It.IsAny<Enrollment>()), Times.Never);
    }

    [Fact]
    public async Task EnrollInCourseAsync_WhenObserverThrows_DoesNotThrowAndReturnsTrue()
    {
        var student = new Student { UserId = UserId };
        var semester = new Semester { IsActive = true };
        var courseId = Guid.NewGuid();

        SetupFind(_students, student);
        SetupFind(_semesters, semester);
        SetupFind<Enrollment>(_enrollments);
        _courses.Setup(c => c.GetByIdAsync(courseId)).ReturnsAsync(new Course());

        var faultyObserver = new Mock<IEnrollmentObserver>();
        faultyObserver.Setup(o => o.OnEnrolled(It.IsAny<Enrollment>())).ThrowsAsync(new InvalidOperationException("Audit logging failed"));

        var subject = new EnrollmentSubject();
        subject.Attach(faultyObserver.Object);

        var service = new StudentPortalService(_uow.Object, subject);

        var act = async () => await service.EnrollInCourseAsync(UserId, courseId);

        await act.Should().NotThrowAsync();
        var result = await service.EnrollInCourseAsync(UserId, courseId);
        result.Should().BeTrue();
    }

    [Fact]
    public async Task AuditEnrollmentObserver_OnEnrolled_AddsAuditLogRecord()
    {
        var observer = new AuditEnrollmentObserver(_uow.Object);
        var enrollment = new Enrollment
        {
            StudentId = Guid.NewGuid(),
            CourseId = Guid.NewGuid(),
            SemesterId = Guid.NewGuid()
        };

        await observer.OnEnrolled(enrollment);

        _auditLogs.Verify(r => r.AddAsync(It.Is<AuditLog>(a =>
            a.Action == "Enroll" &&
            a.EntityName == nameof(Enrollment) &&
            a.EntityId == enrollment.Id.ToString() &&
            a.UserId == enrollment.StudentId.ToString())), Times.Once);
        _uow.Verify(u => u.CompleteAsync(), Times.Once);
    }

    [Fact]
    public async Task EnrollmentSubject_Detach_RemovesObserver()
    {
        var observerMock = new Mock<IEnrollmentObserver>();
        var subject = new EnrollmentSubject();
        subject.Attach(observerMock.Object);
        subject.Detach(observerMock.Object);

        var enrollment = new Enrollment();
        await subject.Notify(enrollment);

        observerMock.Verify(o => o.OnEnrolled(It.IsAny<Enrollment>()), Times.Never);
    }
}

