using System.Net;
using FluentAssertions;
using SIMS.Domain.Constants;
using SIMS.Tests.Support;

namespace SIMS.Tests;

[Trait("Category", "Integration")]
public class RoleAccessIntegrationTests : IClassFixture<SimsWebApplicationFactory>
{
    private readonly SimsWebApplicationFactory _factory;

    public RoleAccessIntegrationTests(SimsWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task StudentsIndex_AsAdministrator_ReturnsOk()
    {
        using var client = _factory.CreateClientAs(AppRoles.Administrator);

        var response = await client.GetAsync("/Students");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task StudentsIndex_AsStudent_IsRedirectedToAccessDenied()
    {
        using var client = _factory.CreateClientAs(AppRoles.Student);

        var response = await client.GetAsync("/Students");

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location!.ToString().Should().Contain("AccessDenied");
    }

    [Fact]
    public async Task StudentsIndex_AsAnonymous_IsRedirectedToLogin()
    {
        using var client = _factory.CreateAnonymousClient();

        var response = await client.GetAsync("/Students");

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location!.ToString().Should().Contain("/Account/Login");
    }

    [Fact]
    public async Task FacultyIndex_AsFaculty_ReturnsOk()
    {
        using var client = _factory.CreateClientAs(AppRoles.Faculty);

        var response = await client.GetAsync("/Faculty");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CoursesIndex_AsFaculty_IsRedirectedToAccessDenied()
    {
        using var client = _factory.CreateClientAs(AppRoles.Faculty);

        var response = await client.GetAsync("/Courses");

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location!.ToString().Should().Contain("AccessDenied");
    }

    [Fact]
    public async Task Profile_AsAdministrator_IsRedirectedToAccessDenied()
    {
        using var client = _factory.CreateClientAs(AppRoles.Administrator);

        var response = await client.GetAsync("/StudentPortal/Profile");

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location!.ToString().Should().Contain("AccessDenied");
    }
}
