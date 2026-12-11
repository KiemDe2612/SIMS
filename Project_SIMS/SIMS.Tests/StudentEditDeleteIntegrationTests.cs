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

/// <summary>Administrator edits and deletes students by posting the same forms as the pages.</summary>
[Trait("Category", "Integration")]
public class StudentEditDeleteIntegrationTests : IClassFixture<SimsWebApplicationFactory>
{
    private readonly SimsWebApplicationFactory _factory;

    public StudentEditDeleteIntegrationTests(SimsWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Edit_SavesTheStudentAndTheAccountName()
    {
        using var client = await AdminAsync();
        var student = await CreateStudentAsync(client, "SE90002");

        var response = await PostAsync(client, $"/Students/Edit/{student.Id}", new()
        {
            ["Id"] = student.Id.ToString(),
            ["FirstName"] = "Edited",
            ["LastName"] = "Tran",
            ["DateOfBirth"] = "2003-02-01",
            ["Address"] = "Da Nang",
            ["DepartmentId"] = student.DepartmentId.ToString()
        });

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var saved = await db.Students.SingleAsync(s => s.Id == student.Id);
        saved.Address.Should().Be("Da Nang");
        saved.DateOfBirth.Should().Be(new DateTime(2003, 2, 1));
        var user = await db.Users.SingleAsync(u => u.Id == student.UserId);
        (user.FirstName, user.LastName).Should().Be(("Edited", "Tran"));
    }

    [Fact]
    public async Task Delete_HidesTheStudentAndDeactivatesTheAccount()
    {
        using var client = await AdminAsync();
        var student = await CreateStudentAsync(client, "SE90003");

        var response = await PostAsync(client, $"/Students/Delete/{student.Id}", new(), "/Students");

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        (await db.Students.AnyAsync(s => s.Id == student.Id)).Should().BeFalse("the query filter hides soft-deleted rows");
        (await db.Students.IgnoreQueryFilters().SingleAsync(s => s.Id == student.Id)).IsDeleted.Should().BeTrue();
        (await db.Users.SingleAsync(u => u.Id == student.UserId)).IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task EditAndDelete_UseTheLinkedAccountWhenItsEmailIsNotTheStudentId()
    {
        using var client = await AdminAsync();
        var student = await CreateStudentAsync(client, "SE90004");
        using (var scope = _factory.Services.CreateScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var user = (await users.FindByIdAsync(student.UserId))!;
            await users.SetEmailAsync(user, "someone.else@sims.com");
        }

        (await client.GetStringAsync($"/Students/Edit/{student.Id}")).Should().Contain("value=\"Demo\"");
        await PostAsync(client, $"/Students/Delete/{student.Id}", new(), "/Students");

        using var check = _factory.Services.CreateScope();
        var db = check.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        (await db.Users.SingleAsync(u => u.Id == student.UserId)).IsActive.Should().BeFalse();
    }

    private async Task<HttpClient> AdminAsync() =>
        _factory.CreateClientAs(AppRoles.Administrator, await SeedLookup.GetUserIdAsync(_factory, SeedLookup.AdminEmail));

    private static async Task<HttpResponseMessage> PostAsync(HttpClient client, string url, Dictionary<string, string> form, string? tokenPage = null)
    {
        var (token, cookies) = await AntiForgeryHelper.GetTokenAsync(client, tokenPage ?? url);
        return await client.SendAsync(AntiForgeryHelper.BuildPost(url, form, token, cookies));
    }

    private async Task<Student> CreateStudentAsync(HttpClient client, string studentId)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var created = await PostAsync(client, "/Students/Create", new()
        {
            ["StudentId"] = studentId,
            ["FirstName"] = "Demo",
            ["LastName"] = "Le",
            ["DateOfBirth"] = "2004-05-10",
            ["Address"] = "Hanoi",
            ["DepartmentId"] = (await db.Departments.FirstAsync()).Id.ToString()
        });
        created.StatusCode.Should().Be(HttpStatusCode.Redirect);
        return await db.Students.SingleAsync(s => s.StudentId == studentId);
    }
}
