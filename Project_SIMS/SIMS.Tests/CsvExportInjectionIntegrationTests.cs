using System.Net;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using SIMS.Domain.Constants;
using SIMS.Domain.Entities;
using SIMS.Persistence.Data;
using SIMS.Tests.Support;

namespace SIMS.Tests;

/// <summary>End-to-end check: a malicious spreadsheet formula stored in a name must not reach the exported CSV as a live formula.</summary>
[Trait("Category", "Security")]
public class CsvExportInjectionIntegrationTests : IClassFixture<SimsWebApplicationFactory>
{
    private const string Formula = "=HYPERLINK(\"http://evil.test\",\"click\")";

    private readonly SimsWebApplicationFactory _factory;

    public CsvExportInjectionIntegrationTests(SimsWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task StudentsExport_NameStartingWithEquals_IsNeutralized()
    {
        await AddStudentWithFirstNameAsync(Formula);
        using var client = _factory.CreateClientAs(AppRoles.Administrator, await SeedLookup.GetUserIdAsync(_factory, SeedLookup.AdminEmail));

        var response = await client.GetAsync("/Students/Export?format=csv");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var csv = await response.Content.ReadAsStringAsync();
        csv.Should().Contain("'=HYPERLINK", "formula cells are prefixed with a single quote");
        csv.Should().NotContain(",=HYPERLINK").And.NotContain("\"=HYPERLINK");
    }

    private async Task AddStudentWithFirstNameAsync(string firstName)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var department = db.Departments.First();
        var user = new AppUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = "csv.injection@test.local",
            Email = "csv.injection@test.local",
            FirstName = firstName,
            LastName = "Tester"
        };
        db.Users.Add(user);
        db.Students.Add(TestDataBuilder.Student().WithStudentId("SE77777").WithUserId(user.Id).InDepartment(department.Id).Build());
        await db.SaveChangesAsync();
    }
}
