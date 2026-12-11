using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SIMS.Domain.Constants;
using SIMS.Domain.Entities;
using SIMS.Persistence.Data;
using SIMS.Tests.Support;

namespace SIMS.Tests;

/// <summary>
/// Posts the Add New Student form exactly as the page sends it (the form has no e-mail field),
/// with the real Identity password rules.
/// </summary>
[Trait("Category", "Integration")]
public class StudentCreateIntegrationTests : IClassFixture<SimsWebApplicationFactory>
{
    private const string StudentId = "SE90001";

    private readonly SimsWebApplicationFactory _factory;

    public StudentCreateIntegrationTests(SimsWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task StudentsCreate_WithTheFieldsOfTheForm_CreatesTheStudentAndTheSignInAccount()
    {
        using var client = _factory.CreateClientAs(AppRoles.Administrator, await SeedLookup.GetUserIdAsync(_factory, SeedLookup.AdminEmail));
        var (token, cookies) = await AntiForgeryHelper.GetTokenAsync(client, "/Students/Create");
        var form = new Dictionary<string, string>
        {
            ["StudentId"] = StudentId,
            ["FirstName"] = "Demo",
            ["LastName"] = "Nguyen Van",
            ["DateOfBirth"] = "2004-05-10",
            ["Address"] = "Hanoi",
            ["DepartmentId"] = await FirstDepartmentIdAsync()
        };

        var response = await client.SendAsync(AntiForgeryHelper.BuildPost("/Students/Create", form, token, cookies));

        response.StatusCode.Should().Be(HttpStatusCode.Redirect, "a saved student returns to the list");
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var user = await users.FindByEmailAsync("se90001@sims.com");
        user.Should().NotBeNull();
        (await users.IsInRoleAsync(user!, AppRoles.Student)).Should().BeTrue();
        (await db.Students.SingleAsync(s => s.StudentId == StudentId)).UserId.Should().Be(user!.Id);
    }

    private async Task<string> FirstDepartmentIdAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return (await db.Departments.FirstAsync()).Id.ToString();
    }
}
