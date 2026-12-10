using System.Net;
using System.Text;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SIMS.Domain.Constants;
using SIMS.Persistence.Data;
using SIMS.Tests.Support;

namespace SIMS.Tests;

[Trait("Category", "Integration")]
public class GradingIntegrationTests : IClassFixture<SimsWebApplicationFactory>
{
    private readonly SimsWebApplicationFactory _factory;

    public GradingIntegrationTests(SimsWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private async Task<HttpClient> FacultyClientAsync(string email = SeedLookup.FacultyEmail) =>
        _factory.CreateClientAs(AppRoles.Faculty, await SeedLookup.GetUserIdAsync(_factory, email));

    private async Task<HttpClient> AdminClientAsync() =>
        _factory.CreateClientAs(AppRoles.Administrator, await SeedLookup.GetUserIdAsync(_factory, SeedLookup.AdminEmail));

    [Fact]
    public async Task ReportsIndex_AsAnonymous_RedirectsToLogin()
    {
        using var client = _factory.CreateAnonymousClient();

        var response = await client.GetAsync("/Reports");

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location!.ToString().Should().Contain("/Account/Login");
    }

    [Fact]
    public async Task ReportsIndex_AsStudent_IsForbidden()
    {
        using var client = _factory.CreateClientAs(AppRoles.Student);

        var response = await client.GetAsync("/Reports");

        response.Headers.Location!.ToString().Should().Contain("AccessDenied");
    }

    [Fact]
    public async Task CourseReport_OwnCourse_ShowsStatistics()
    {
        var course = await SeedLookup.GetCourseOwnedByAsync(_factory, SeedLookup.FacultyEmail);
        using var client = await FacultyClientAsync();

        var response = await client.GetAsync($"/Reports/Course/{course.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync()).Should().Contain("grade-summary").And.Contain(course.Code);
    }

    [Fact]
    public async Task CourseReport_CourseOfAnotherFaculty_IsForbidden()
    {
        var foreign = await SeedLookup.GetCourseOwnedByAsync(_factory, SeedLookup.OtherFacultyEmail);
        using var client = await FacultyClientAsync();

        var response = await client.GetAsync($"/Reports/Course/{foreign.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location!.ToString().Should().Contain("AccessDenied");
    }

    [Fact]
    public async Task ExportCourse_OfAnotherFaculty_IsForbidden()
    {
        var foreign = await SeedLookup.GetCourseOwnedByAsync(_factory, SeedLookup.OtherFacultyEmail);
        using var client = await FacultyClientAsync();

        var response = await client.GetAsync($"/Reports/ExportCourse/{foreign.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
    }

    [Fact]
    public async Task ExportCourse_OwnCourse_ReturnsCsvWithSummary()
    {
        var course = await SeedLookup.GetCourseOwnedByAsync(_factory, SeedLookup.FacultyEmail);
        using var client = await FacultyClientAsync();

        var response = await client.GetAsync($"/Reports/ExportCourse/{course.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.Should().Be("text/csv");
        (await response.Content.ReadAsStringAsync()).Should().Contain("Course,Title,Enrolled").And.Contain(course.Code);
    }

    [Fact]
    public async Task SemesterReport_AsAdministrator_ShowsRankingWithChosenScale()
    {
        // Spring 2026 is the seeded semester that has grades (Fall 2026 enrollments are still ungraded).
        Guid springId;
        using (var scope = _factory.Services.CreateScope())
        {
            springId = (await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Semesters.FirstAsync(s => s.Name == "Spring 2026")).Id;
        }
        using var client = await AdminClientAsync();

        var response = await client.GetAsync($"/Reports/Semester?semesterId={springId}&scale=LetterGradeStrategy&top=5");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
        html.Should().Contain("top-students").And.Contain("Letter Grade Scale").And.Contain("Top 5 students");
    }

    [Fact]
    public async Task SemesterReport_AsFaculty_IsForbidden()
    {
        using var client = await FacultyClientAsync();

        var response = await client.GetAsync("/Reports/Semester");

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location!.ToString().Should().Contain("AccessDenied");
    }

    [Fact]
    public async Task ImportGrades_OwnCourse_UpdatesGradeAndWritesAuditLog()
    {
        var course = await SeedLookup.GetCourseOwnedByAsync(_factory, SeedLookup.FacultyEmail);
        string studentCode;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var enrollment = await db.Enrollments.Where(e => e.CourseId == course.Id).Include(e => e.Student).FirstAsync();
            studentCode = enrollment.Student!.StudentId;
        }
        using var client = await FacultyClientAsync();
        var (token, cookies) = await AntiForgeryHelper.GetTokenAsync(client, $"/Faculty/ImportGrades/{course.Id}");

        var form = new MultipartFormDataContent
        {
            { new StringContent(token), "__RequestVerificationToken" },
            { new ByteArrayContent(Encoding.UTF8.GetBytes($"StudentId,Grade\n{studentCode},9.5\nZZ00000,5\n")), "file", "grades.csv" }
        };
        var request = new HttpRequestMessage(HttpMethod.Post, $"/Faculty/ImportGrades/{course.Id}") { Content = form };
        request.Headers.Add("Cookie", cookies);
        var response = await client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync()).Should().Contain("not enrolled");
        using var verify = _factory.Services.CreateScope();
        var context = verify.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        (await context.Enrollments.Where(e => e.CourseId == course.Id && e.Student!.StudentId == studentCode).Select(e => e.Grade).FirstAsync()).Should().Be(9.5);
        (await context.AuditLogs.CountAsync(a => a.Action == "ImportGrades" && a.EntityId == course.Id.ToString())).Should().Be(1);
    }

    [Fact]
    public async Task ImportGrades_CourseOfAnotherFaculty_IsForbidden()
    {
        var foreign = await SeedLookup.GetCourseOwnedByAsync(_factory, SeedLookup.OtherFacultyEmail);
        using var client = await FacultyClientAsync();

        var response = await client.GetAsync($"/Faculty/ImportGrades/{foreign.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location!.ToString().Should().Contain("AccessDenied");
    }
}
