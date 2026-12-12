using System.Text;
using FluentAssertions;
using Moq;
using SIMS.Application.DTOs;
using SIMS.Application.Interfaces;
using SIMS.Application.Services.Grading;
using SIMS.Domain.Entities;
using SIMS.Tests.Support;

namespace SIMS.Tests;

[Trait("Category", "Unit")]
public class GradeImportServiceTests
{
    private readonly FakeUnitOfWork _uow = new();
    private readonly Mock<IGradeObserver> _observer = new();
    private readonly GradeImportService _service;
    private readonly Faculty _owner = new() { UserId = "owner-user", FacultyId = "F1", Title = "Dr" };
    private readonly Faculty _other = new() { UserId = "other-user", FacultyId = "F2", Title = "Dr" };
    private readonly Course _course;
    private readonly Enrollment _first;
    private readonly Enrollment _second;

    public GradeImportServiceTests()
    {
        _uow.InMemory<Faculty>().AddRangeAsync(new[] { _owner, _other }).Wait();
        _course = TestDataBuilder.Course().WithCode("PRN211").TaughtBy(_owner.Id).Build();
        _uow.InMemory<Course>().AddAsync(_course).Wait();
        var s1 = TestDataBuilder.Student().WithStudentId("SE10001").Build();
        var s2 = TestDataBuilder.Student().WithStudentId("SE10002").Build();
        _uow.InMemory<Student>().AddRangeAsync(new[] { s1, s2 }).Wait();
        var semester = TestDataBuilder.Semester().Build();
        _first = TestDataBuilder.Enrollment().For(s1.Id, _course.Id, semester.Id).Build();
        _second = TestDataBuilder.Enrollment().For(s2.Id, _course.Id, semester.Id).WithGrade(4.0).Build();
        _uow.InMemory<Enrollment>().AddRangeAsync(new[] { _first, _second }).Wait();
        _service = new GradeImportService(_uow, new[] { _observer.Object });
    }

    private static MemoryStream Csv(params string[] lines) => new(Encoding.UTF8.GetBytes(string.Join("\n", lines) + "\n"));

    [Fact]
    public async Task ImportAsync_ValidRows_UpdatesGradesAndNotifiesObserverOnce()
    {
        using var csv = Csv("StudentId,Grade", "SE10001,8.5", "SE10002,6");

        var result = await _service.ImportAsync(_course.Id, "owner-user", false, csv);

        result.Imported.Should().Be(2);
        _first.Grade.Should().Be(8.5);
        _second.Grade.Should().Be(6);
        _observer.Verify(o => o.OnGradesImportedAsync(It.Is<GradesImportedEvent>(e => e.GradesUpdated == 2 && e.CourseCode == "PRN211" && e.ActorUserId == "owner-user")), Times.Once);
        _uow.CompleteCallCount.Should().Be(1);
    }

    [Theory]
    [InlineData("11", "between 0 and 10")]
    [InlineData("-0.5", "between 0 and 10")]
    [InlineData("abc", "not a number")]
    [InlineData("8,5", "not a number")]
    [InlineData("NaN", "not a number")]
    public async Task ImportAsync_InvalidGrade_IsRejectedAndKeepsOldGrade(string grade, string expectedMessagePart)
    {
        using var csv = Csv("StudentId,Grade", $"SE10002,\"{grade}\"");

        var result = await _service.ImportAsync(_course.Id, "owner-user", false, csv);

        result.Errors.Should().ContainSingle().Which.Message.Should().Contain(expectedMessagePart);
        _second.Grade.Should().Be(4.0);
        _observer.Verify(o => o.OnGradesImportedAsync(It.IsAny<GradesImportedEvent>()), Times.Never);
    }

    [Fact]
    public async Task ImportAsync_StudentNotEnrolledInTheCourse_IsReportedAndOthersStillImported()
    {
        using var csv = Csv("StudentId,Grade", "SE99999,7", "SE10001,9");

        var result = await _service.ImportAsync(_course.Id, "owner-user", false, csv);

        result.Imported.Should().Be(1);
        result.Errors.Should().ContainSingle().Which.Message.Should().Contain("not enrolled");
        _first.Grade.Should().Be(9);
    }

    [Fact]
    public async Task ImportAsync_EmptyGradeCell_ClearsTheGrade()
    {
        using var csv = Csv("StudentId,Grade", "SE10002,");

        await _service.ImportAsync(_course.Id, "owner-user", false, csv);

        _second.Grade.Should().BeNull();
    }

    [Fact]
    public async Task ImportAsync_DuplicateStudentInFile_SecondRowIsRejected()
    {
        using var csv = Csv("StudentId,Grade", "SE10001,7", "SE10001,9");

        var result = await _service.ImportAsync(_course.Id, "owner-user", false, csv);

        result.Errors.Should().ContainSingle().Which.RowNumber.Should().Be(3);
        _first.Grade.Should().Be(7);
    }

    [Fact]
    public async Task ImportAsync_FacultyWhoDoesNotTeachTheCourse_IsRejected()
    {
        using var csv = Csv("StudentId,Grade", "SE10001,10");

        var act = () => _service.ImportAsync(_course.Id, "other-user", false, csv);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        _first.Grade.Should().BeNull();
        _observer.Verify(o => o.OnGradesImportedAsync(It.IsAny<GradesImportedEvent>()), Times.Never);
    }

    [Fact]
    public async Task ImportAsync_UnknownUser_IsRejected()
    {
        using var csv = Csv("StudentId,Grade", "SE10001,10");

        var act = () => _service.ImportAsync(_course.Id, "nobody", false, csv);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task ImportAsync_Administrator_MayImportForAnyCourse()
    {
        using var csv = Csv("StudentId,Grade", "SE10001,10");

        var result = await _service.ImportAsync(_course.Id, "admin-user", true, csv);

        result.Imported.Should().Be(1);
    }

    [Fact]
    public async Task ImportAsync_UnknownCourse_ThrowsKeyNotFound()
    {
        using var csv = Csv("StudentId,Grade", "SE10001,10");

        var act = () => _service.ImportAsync(Guid.NewGuid(), "admin-user", true, csv);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task ImportAsync_MissingGradeColumn_ReturnsHeaderError()
    {
        using var csv = Csv("StudentId,Mark", "SE10001,10");

        var result = await _service.ImportAsync(_course.Id, "owner-user", false, csv);

        result.Errors.Should().ContainSingle().Which.Message.Should().Contain("Missing required column");
    }

    [Fact]
    public async Task ImportAsync_EmptyFile_ReturnsEmptyFileErrorWithoutSaving()
    {
        // Arrange
        using var csv = new MemoryStream();

        // Act
        var result = await _service.ImportAsync(_course.Id, "owner-user", false, csv);

        // Assert
        result.Errors.Should().ContainSingle().Which.Message.Should().Contain("empty");
        _uow.CompleteCallCount.Should().Be(0);
    }

    [Fact]
    public async Task ImportAsync_BlankStudentId_IsReportedAndOthersStillImported()
    {
        // Arrange
        using var csv = Csv("StudentId,Grade", ",7", "SE10001,9");

        // Act
        var result = await _service.ImportAsync(_course.Id, "owner-user", false, csv);

        // Assert
        result.Imported.Should().Be(1);
        var error = result.Errors.Should().ContainSingle().Which;
        error.RowNumber.Should().Be(2);
        error.Message.Should().Contain("StudentId is required");
        _first.Grade.Should().Be(9);
    }

    [Fact]
    public async Task ImportAsync_StudentRetakingTheCourse_UpdatesOnlyTheLatestSemester()
    {
        // Arrange: the older enrollment is stored after the current one, so storage order cannot decide the result.
        var oldSemester = TestDataBuilder.Semester().WithName("Fall 2025").Inactive().Build();
        oldSemester.StartDate = new DateTime(2025, 9, 1);
        var currentSemester = TestDataBuilder.Semester().Build();
        await _uow.InMemory<Semester>().AddRangeAsync(new[] { oldSemester, currentSemester });
        var student = TestDataBuilder.Student().WithStudentId("SE10003").Build();
        await _uow.InMemory<Student>().AddAsync(student);
        var current = TestDataBuilder.Enrollment().For(student.Id, _course.Id, currentSemester.Id).Build();
        var previous = TestDataBuilder.Enrollment().For(student.Id, _course.Id, oldSemester.Id).WithGrade(3.0).Build();
        await _uow.InMemory<Enrollment>().AddRangeAsync(new[] { current, previous });
        using var csv = Csv("StudentId,Grade", "SE10003,8");

        // Act
        var result = await _service.ImportAsync(_course.Id, "owner-user", false, csv);

        // Assert
        result.Imported.Should().Be(1);
        current.Grade.Should().Be(8);
        previous.Grade.Should().Be(3.0);
    }
}
