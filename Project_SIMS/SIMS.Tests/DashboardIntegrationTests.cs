using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SIMS.Domain.Constants;
using SIMS.Persistence.Data;
using SIMS.Tests.Support;

namespace SIMS.Tests;

/// <summary>The dashboard chart shows the stored students per department, not fixed numbers.</summary>
[Trait("Category", "Integration")]
public class DashboardIntegrationTests : IClassFixture<SimsWebApplicationFactory>
{
    private readonly SimsWebApplicationFactory _factory;

    public DashboardIntegrationTests(SimsWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Dashboard_ChartMatchesTheStudentsInTheDatabase()
    {
        using var client = _factory.CreateClientAs(AppRoles.Administrator, await SeedLookup.GetUserIdAsync(_factory, SeedLookup.AdminEmail));

        var html = await client.GetStringAsync("/");

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var expected = await db.Students
            .GroupBy(s => s.Department!.Name)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.Name, g => g.Count);
        var names = JsonSerializer.Deserialize<string[]>(Regex.Match(html, @"labels: (\[.*?\]),").Groups[1].Value)!;
        var counts = JsonSerializer.Deserialize<int[]>(Regex.Match(html, @"data: (\[[\d,]*\]),").Groups[1].Value)!;

        names.Zip(counts).ToDictionary(p => p.First, p => p.Second).Should().BeEquivalentTo(expected);
        html.Should().NotContain("Sample data");
    }

    [Fact]
    public async Task Dashboard_ShowsRecentEnrollmentsToTheAdministratorOnly()
    {
        using var admin = _factory.CreateClientAs(AppRoles.Administrator, await SeedLookup.GetUserIdAsync(_factory, SeedLookup.AdminEmail));
        using var anonymous = _factory.CreateClient();
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var latest = await db.Enrollments.OrderByDescending(e => e.EnrollmentDate).Select(e => e.Student!.StudentId).FirstAsync();

        (await admin.GetStringAsync("/")).Should().Contain("Recent Enrollments").And.Contain($">{latest}</td>");
        (await anonymous.GetStringAsync("/")).Should().NotContain("Recent Enrollments").And.NotContain(latest);
    }
}
