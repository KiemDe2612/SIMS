using SIMS.Domain.Entities;

namespace SIMS.Tests.Support;

/// <summary>
/// Fluent builders for domain entities with sensible defaults, so a test only states the values it cares about.
/// </summary>
public static class TestDataBuilder
{
    public static DepartmentBuilder Department() => new();
    public static StudentBuilder Student() => new();
    public static CourseBuilder Course() => new();
    public static SemesterBuilder Semester() => new();
    public static EnrollmentBuilder Enrollment() => new();

    public sealed class DepartmentBuilder
    {
        private readonly Department _entity = new() { Code = "SE", Name = "Software Engineering", Description = "Test department" };
        public DepartmentBuilder WithCode(string code) { _entity.Code = code; return this; }
        public DepartmentBuilder WithName(string name) { _entity.Name = name; return this; }
        public Department Build() => _entity;
    }

    public sealed class StudentBuilder
    {
        private readonly Student _entity = new()
        {
            UserId = Guid.NewGuid().ToString(),
            StudentId = "SE10000",
            DateOfBirth = new DateTime(2003, 1, 1),
            Address = "Hanoi",
            EnrollmentDate = new DateTime(2024, 9, 1),
            DepartmentId = Guid.NewGuid()
        };
        public StudentBuilder WithStudentId(string studentId) { _entity.StudentId = studentId; return this; }
        public StudentBuilder InDepartment(Guid departmentId) { _entity.DepartmentId = departmentId; return this; }
        public StudentBuilder WithUserId(string userId) { _entity.UserId = userId; return this; }
        public StudentBuilder Deleted() { _entity.IsDeleted = true; return this; }
        public Student Build() => _entity;
    }

    public sealed class CourseBuilder
    {
        private readonly Course _entity = new()
        {
            Code = "PRN211",
            Title = "Basic Cross-Platform App with .NET",
            Description = "Test course",
            Credits = 3,
            DepartmentId = Guid.NewGuid()
        };
        public CourseBuilder WithCode(string code) { _entity.Code = code; return this; }
        public CourseBuilder WithCredits(int credits) { _entity.Credits = credits; return this; }
        public CourseBuilder InDepartment(Guid departmentId) { _entity.DepartmentId = departmentId; return this; }
        public CourseBuilder TaughtBy(Guid facultyId) { _entity.AssignedFacultyId = facultyId; return this; }
        public Course Build() => _entity;
    }

    public sealed class SemesterBuilder
    {
        private readonly Semester _entity = new()
        {
            Name = "Fall 2026",
            StartDate = new DateTime(2026, 9, 1),
            EndDate = new DateTime(2026, 12, 31),
            IsActive = true
        };
        public SemesterBuilder WithName(string name) { _entity.Name = name; return this; }
        public SemesterBuilder Inactive() { _entity.IsActive = false; return this; }
        public Semester Build() => _entity;
    }

    public sealed class EnrollmentBuilder
    {
        private readonly Enrollment _entity = new()
        {
            StudentId = Guid.NewGuid(),
            CourseId = Guid.NewGuid(),
            SemesterId = Guid.NewGuid(),
            EnrollmentDate = new DateTime(2026, 9, 2)
        };
        public EnrollmentBuilder For(Guid studentId, Guid courseId, Guid semesterId)
        {
            _entity.StudentId = studentId;
            _entity.CourseId = courseId;
            _entity.SemesterId = semesterId;
            return this;
        }
        public EnrollmentBuilder WithGrade(double? grade) { _entity.Grade = grade; return this; }
        public Enrollment Build() => _entity;
    }
}
