using System.Net;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using SIMS.Domain.Constants;
using SIMS.Domain.Entities;
using SIMS.Persistence.Data;
using SIMS.Tests.Support;

namespace SIMS.Tests;

[Trait("Category", "Integration")]
public class PagingIntegrationTests : IClassFixture<SimsWebApplicationFactory>
{
    private readonly SimsWebApplicationFactory _factory;

    public PagingIntegrationTests(SimsWebApplicationFactory factory)
    {
        _factory = factory;
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        if (db.Students.Any(s => s.StudentId == "PG00001")) return;

        var department = db.Departments.First();
        for (var i = 1; i <= 45; i++)
        {
            var user = new AppUser { UserName = $"pg{i}@t.local", Email = $"pg{i}@t.local", FirstName = $"Paging{i:D2}", LastName = "Tester" };
            db.Users.Add(user);
            db.Students.Add(TestDataBuilder.Student().WithStudentId($"PG{i:D5}").WithUserId(user.Id).InDepartment(department.Id).Build());
        }
        db.SaveChanges();
    }

    private async Task<string> GetAsAdminAsync(string url)
    {
        using var client = _factory.CreateClientAs(AppRoles.Administrator, await SeedLookup.GetUserIdAsync(_factory, SeedLookup.AdminEmail));
        var response = await client.GetAsync(url);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        return await response.Content.ReadAsStringAsync();
    }

    [Fact]
    public async Task StudentsIndex_SecondPage_ShowsRowsTwentyOneToForty()
    {
        var html = await GetAsAdminAsync("/Students?q=PG&page=2&pageSize=20");

        html.Should().Contain("PG00021").And.Contain("PG00040");
        html.Should().NotContain("PG00020").And.NotContain("PG00041");
        html.Should().Contain("21–40 trong tổng số 45");
    }

    [Fact]
    public async Task StudentsIndex_PagerLinks_KeepTheSearchText()
    {
        var html = await GetAsAdminAsync("/Students?q=PG&pageSize=20");

        html.Should().Contain("q=PG").And.Contain("page=2");
    }

    [Fact]
    public async Task StudentsIndex_SearchWithNoMatch_ShowsEmptyState()
    {
        var html = await GetAsAdminAsync("/Students?q=zzzzzz-no-match");

        html.Should().Contain("Không có sinh viên phù hợp").And.Contain("Không có bản ghi");
    }

    [Fact]
    public async Task StudentsIndex_InvalidPageAndSize_DoNotFail()
    {
        var html = await GetAsAdminAsync("/Students?page=-4&pageSize=100000");

        html.Should().Contain("Quản lý Sinh viên");
    }

    [Fact]
    public async Task CoursesIndex_Search_FiltersRows()
    {
        var html = await GetAsAdminAsync("/Courses?q=PRN211");

        html.Should().Contain("PRN211").And.NotContain("MGT101");
    }
}
