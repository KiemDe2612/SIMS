using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SIMS.Domain.Entities;
using SIMS.Persistence.Data;

namespace SIMS.Tests.Support;

/// <summary>Reads ids of the users and courses created by DbInitializer, so tests can sign in as real accounts.</summary>
public static class SeedLookup
{
    public const string AdminEmail = "admin@sims.com";
    public const string FacultyEmail = "faculty@sims.com";
    public const string OtherFacultyEmail = "faculty2@sims.com";
    public const string StudentEmail = "student@sims.com";

    public static async Task<string> GetUserIdAsync(WebApplicationFactory<Program> factory, string email)
    {
        using var scope = factory.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var user = await users.FindByEmailAsync(email);
        return user?.Id ?? throw new InvalidOperationException($"Seed user '{email}' was not found.");
    }

    /// <summary>Returns a course assigned to the faculty member with the given account email.</summary>
    public static async Task<Course> GetCourseOwnedByAsync(WebApplicationFactory<Program> factory, string facultyEmail)
    {
        var userId = await GetUserIdAsync(factory, facultyEmail);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var faculty = await db.Faculties.FirstAsync(f => f.UserId == userId);
        return await db.Courses.FirstAsync(c => c.AssignedFacultyId == faculty.Id);
    }
}
