using System.Net;
using FluentAssertions;
using SIMS.Domain.Constants;
using SIMS.Tests.Support;

namespace SIMS.Tests;

/// <summary>State-changing endpoints must reject a POST that carries no valid anti-forgery token (CSRF protection).</summary>
[Trait("Category", "Security")]
public class AntiForgerySecurityTests : IClassFixture<SimsWebApplicationFactory>
{
    private readonly SimsWebApplicationFactory _factory;

    public AntiForgerySecurityTests(SimsWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task StudentCreate_PostWithoutToken_IsRejectedWithBadRequest()
    {
        using var client = _factory.CreateClientAs(AppRoles.Administrator);
        var form = new Dictionary<string, string> { ["StudentId"] = "SE99999", ["FirstName"] = "A", ["LastName"] = "B" };

        var response = await client.SendAsync(AntiForgeryHelper.BuildPost("/Students/Create", form, token: null, cookieHeader: string.Empty));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CourseDelete_PostWithoutToken_IsRejectedWithBadRequest()
    {
        using var client = _factory.CreateClientAs(AppRoles.Administrator);

        var response = await client.SendAsync(AntiForgeryHelper.BuildPost($"/Courses/Delete/{Guid.NewGuid()}", new Dictionary<string, string>(), null, string.Empty));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task SaveGrades_PostWithoutToken_IsRejectedWithBadRequest()
    {
        var facultyId = await SeedLookup.GetUserIdAsync(_factory, SeedLookup.FacultyEmail);
        using var client = _factory.CreateClientAs(AppRoles.Faculty, facultyId);

        var response = await client.SendAsync(AntiForgeryHelper.BuildPost("/Faculty/SaveGrades", new Dictionary<string, string> { ["courseId"] = Guid.NewGuid().ToString() }, null, string.Empty));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task StudentEnroll_PostWithoutToken_IsRejectedWithBadRequest()
    {
        var studentId = await SeedLookup.GetUserIdAsync(_factory, SeedLookup.StudentEmail);
        using var client = _factory.CreateClientAs(AppRoles.Student, studentId);

        var response = await client.SendAsync(AntiForgeryHelper.BuildPost("/StudentPortal/Enroll", new Dictionary<string, string> { ["courseId"] = Guid.NewGuid().ToString() }, null, string.Empty));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
