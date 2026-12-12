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

    [Theory]
    [InlineData("/Courses/Create", AppRoles.Administrator, SeedLookup.AdminEmail)]
    [InlineData("/Courses/Edit/11111111-1111-1111-1111-111111111111", AppRoles.Administrator, SeedLookup.AdminEmail)]
    [InlineData("/Students/Import", AppRoles.Administrator, SeedLookup.AdminEmail)]
    [InlineData("/Students/Edit/11111111-1111-1111-1111-111111111111", AppRoles.Administrator, SeedLookup.AdminEmail)]
    [InlineData("/Students/Delete/11111111-1111-1111-1111-111111111111", AppRoles.Administrator, SeedLookup.AdminEmail)]
    [InlineData("/Faculty/ImportGrades/11111111-1111-1111-1111-111111111111", AppRoles.Faculty, SeedLookup.FacultyEmail)]
    [InlineData("/StudentPortal/Drop", AppRoles.Student, SeedLookup.StudentEmail)]
    public async Task Post_WithoutToken_IsRejectedWithBadRequest(string url, string role, string email)
    {
        using var client = _factory.CreateClientAs(role, await SeedLookup.GetUserIdAsync(_factory, email));

        var response = await client.SendAsync(AntiForgeryHelper.BuildPost(url, new Dictionary<string, string>(), token: null, cookieHeader: string.Empty));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest, $"{url} must not accept a POST without a token");
    }
}
