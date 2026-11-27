using System.Net;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using SIMS.Domain.Constants;
using SIMS.Domain.Entities;
using SIMS.Persistence.Data;
using SIMS.Tests.Support;

namespace SIMS.Tests;

/// <summary>A faculty member may only view and change grades of the courses assigned to them.</summary>
[Trait("Category", "Security")]
public class FacultyOwnershipSecurityTests : IClassFixture<SimsWebApplicationFactory>
{
    private readonly SimsWebApplicationFactory _factory;

    public FacultyOwnershipSecurityTests(SimsWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CourseGrades_OwnCourse_ReturnsOk()
    {
        var course = await SeedLookup.GetCourseOwnedByAsync(_factory, SeedLookup.FacultyEmail);
        using var client = _factory.CreateClientAs(AppRoles.Faculty, await SeedLookup.GetUserIdAsync(_factory, SeedLookup.FacultyEmail));

        var response = await client.GetAsync($"/Faculty/CourseGrades/{course.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CourseGrades_CourseOfAnotherFaculty_IsForbidden()
    {
        var foreignCourse = await SeedLookup.GetCourseOwnedByAsync(_factory, SeedLookup.OtherFacultyEmail);
        using var client = _factory.CreateClientAs(AppRoles.Faculty, await SeedLookup.GetUserIdAsync(_factory, SeedLookup.FacultyEmail));

        var response = await client.GetAsync($"/Faculty/CourseGrades/{foreignCourse.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location!.ToString().Should().Contain("AccessDenied");
    }

    [Fact]
    public async Task CourseGrades_AsAdministrator_CanOpenAnyCourse()
    {
        var course = await SeedLookup.GetCourseOwnedByAsync(_factory, SeedLookup.OtherFacultyEmail);
        using var client = _factory.CreateClientAs(AppRoles.Administrator, await SeedLookup.GetUserIdAsync(_factory, SeedLookup.AdminEmail));

        var response = await client.GetAsync($"/Faculty/CourseGrades/{course.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task SaveGrades_ForCourseOfAnotherFaculty_DoesNotChangeTheGrade()
    {
        // Arrange: an enrollment in a course that belongs to faculty2, with no grade yet.
        var foreignCourse = await SeedLookup.GetCourseOwnedByAsync(_factory, SeedLookup.OtherFacultyEmail);
        var enrollmentId = await AddUngradedEnrollmentAsync(foreignCourse.Id);

        var ownCourse = await SeedLookup.GetCourseOwnedByAsync(_factory, SeedLookup.FacultyEmail);
        using var client = _factory.CreateClientAs(AppRoles.Faculty, await SeedLookup.GetUserIdAsync(_factory, SeedLookup.FacultyEmail));
        // The anti-forgery token comes from a page the attacker is allowed to open.
        var (token, cookies) = await AntiForgeryHelper.GetTokenAsync(client, $"/Faculty/CourseGrades/{ownCourse.Id}");

        var form = new Dictionary<string, string>
        {
            ["courseId"] = foreignCourse.Id.ToString(),
            ["updates[0].EnrollmentId"] = enrollmentId.ToString(),
            ["updates[0].Grade"] = "10"
        };

        // Act
        var response = await client.SendAsync(AntiForgeryHelper.BuildPost("/Faculty/SaveGrades", form, token, cookies));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location!.ToString().Should().Contain("AccessDenied");
        (await ReadGradeAsync(enrollmentId)).Should().BeNull("a faculty member must not grade a course they do not teach");
    }

    private async Task<Guid> AddUngradedEnrollmentAsync(Guid courseId)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var student = db.Students.First();
        var semester = db.Semesters.First();
        var enrollment = TestDataBuilder.Enrollment().For(student.Id, courseId, semester.Id).WithGrade(null).Build();
        db.Enrollments.Add(enrollment);
        await db.SaveChangesAsync();
        return enrollment.Id;
    }

    private async Task<double?> ReadGradeAsync(Guid enrollmentId)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return (await db.Enrollments.FindAsync(enrollmentId))!.Grade;
    }
}
