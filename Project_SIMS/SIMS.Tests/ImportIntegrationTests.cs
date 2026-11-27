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
public class ImportIntegrationTests : IClassFixture<SimsWebApplicationFactory>
{
    private readonly SimsWebApplicationFactory _factory;

    public ImportIntegrationTests(SimsWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Import_AsAdministrator_UploadsCsvAndShowsResult()
    {
        using var client = _factory.CreateClientAs(AppRoles.Administrator, await SeedLookup.GetUserIdAsync(_factory, SeedLookup.AdminEmail));
        var (token, cookies) = await AntiForgeryHelper.GetTokenAsync(client, "/Students/Import");
        var csv = "StudentId,FirstName,LastName,Email,DateOfBirth,Address,DepartmentCode\n" +
                  "SE55501,An,Nguyen,se55501@import.test,2003-05-10,Hanoi,SE\n" +
                  "SE55502,Binh,Tran,se55502@import.test,not-a-date,Hanoi,SE\n";

        var form = new MultipartFormDataContent
        {
            { new StringContent(token), "__RequestVerificationToken" },
            { new ByteArrayContent(Encoding.UTF8.GetBytes(csv)), "file", "students.csv" }
        };
        var request = new HttpRequestMessage(HttpMethod.Post, "/Students/Import") { Content = form };
        request.Headers.Add("Cookie", cookies);
        var response = await client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var html = await response.Content.ReadAsStringAsync();
        html.Should().Contain("import-result").And.Contain("DateOfBirth");
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        (await db.Students.CountAsync(s => s.StudentId == "SE55501")).Should().Be(1);
        (await db.Students.CountAsync(s => s.StudentId == "SE55502")).Should().Be(0);
    }

    [Fact]
    public async Task Import_NonCsvFile_IsRejected()
    {
        using var client = _factory.CreateClientAs(AppRoles.Administrator, await SeedLookup.GetUserIdAsync(_factory, SeedLookup.AdminEmail));
        var (token, cookies) = await AntiForgeryHelper.GetTokenAsync(client, "/Students/Import");
        var form = new MultipartFormDataContent
        {
            { new StringContent(token), "__RequestVerificationToken" },
            { new ByteArrayContent(Encoding.UTF8.GetBytes("MZ")), "file", "malware.exe" }
        };
        var request = new HttpRequestMessage(HttpMethod.Post, "/Students/Import") { Content = form };
        request.Headers.Add("Cookie", cookies);

        var response = await client.SendAsync(request);

        (await response.Content.ReadAsStringAsync()).Should().Contain("Only .csv files are accepted");
    }

    [Theory]
    [InlineData(AppRoles.Student)]
    [InlineData(AppRoles.Faculty)]
    public async Task Import_AsNonAdministrator_IsForbidden(string role)
    {
        using var client = _factory.CreateClientAs(role);

        var response = await client.GetAsync("/Students/Import");

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location!.ToString().Should().Contain("AccessDenied");
    }

    [Fact]
    public async Task Import_PostWithoutAntiForgeryToken_IsRejected()
    {
        using var client = _factory.CreateClientAs(AppRoles.Administrator);
        var form = new MultipartFormDataContent { { new ByteArrayContent(new byte[] { 1 }), "file", "a.csv" } };

        var response = await client.PostAsync("/Students/Import", form);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
