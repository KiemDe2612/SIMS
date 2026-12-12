using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SIMS.Domain.Entities;
using SIMS.Persistence.Data;

namespace SIMS.Tests;

[Trait("Category", "Integration")]
public class LargeDatasetSeederTests : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly ApplicationDbContext _context;
    private readonly LargeDatasetOptions _small = new(Students: 120, Courses: 25, EnrollmentsPerStudent: 4);

    public LargeDatasetSeederTests()
    {
        _connection.Open();
        _context = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(_connection).Options);
        _context.Database.EnsureCreated();
        _context.Departments.AddRange(new Department { Code = "SE", Name = "SE" }, new Department { Code = "BA", Name = "BA" });
        _context.Semesters.AddRange(
            new Semester { Name = "Fall", StartDate = DateTime.Today, EndDate = DateTime.Today.AddMonths(4), IsActive = true },
            new Semester { Name = "Spring", StartDate = DateTime.Today.AddYears(-1), EndDate = DateTime.Today.AddMonths(-8) });
        _context.SaveChanges();
    }

    [Fact]
    public async Task SeedAsync_CreatesRequestedNumberOfStudentsCoursesAndEnrollments()
    {
        await LargeDatasetSeeder.SeedAsync(_context, _small);

        (await _context.Students.CountAsync()).Should().Be(120);
        (await _context.Courses.CountAsync()).Should().Be(25);
        (await _context.Enrollments.CountAsync()).Should().Be(120 * 4);
    }

    [Fact]
    public async Task SeedAsync_RunTwice_DoesNotDuplicateData()
    {
        await LargeDatasetSeeder.SeedAsync(_context, _small);
        await LargeDatasetSeeder.SeedAsync(_context, _small);

        (await _context.Students.CountAsync()).Should().Be(120);
        (await _context.Courses.CountAsync()).Should().Be(25);
        (await _context.Enrollments.CountAsync()).Should().Be(480);
    }

    [Fact]
    public async Task SeedAsync_SameSeed_ProducesIdenticalGrades()
    {
        await LargeDatasetSeeder.SeedAsync(_context, _small);
        var first = await _context.Enrollments.Select(e => e.Grade).OrderBy(g => g).ToListAsync();

        using var other = new SqliteConnection("DataSource=:memory:");
        other.Open();
        using var context2 = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(other).Options);
        context2.Database.EnsureCreated();
        context2.Departments.AddRange(new Department { Code = "SE", Name = "SE" }, new Department { Code = "BA", Name = "BA" });
        context2.Semesters.AddRange(
            new Semester { Name = "Fall", StartDate = DateTime.Today, EndDate = DateTime.Today.AddMonths(4), IsActive = true },
            new Semester { Name = "Spring", StartDate = DateTime.Today.AddYears(-1), EndDate = DateTime.Today.AddMonths(-8) });
        context2.SaveChanges();
        await LargeDatasetSeeder.SeedAsync(context2, _small);
        var second = await context2.Enrollments.Select(e => e.Grade).OrderBy(g => g).ToListAsync();

        second.Should().Equal(first);
    }

    [Fact]
    public async Task SeedAsync_AStudentNeverGetsTheSameCourseTwice()
    {
        await LargeDatasetSeeder.SeedAsync(_context, new LargeDatasetOptions(50, 500, 10));

        var duplicates = await _context.Enrollments.GroupBy(e => new { e.StudentId, e.CourseId }).CountAsync(g => g.Count() > 1);

        duplicates.Should().Be(0);
    }

    [Theory]
    [InlineData(26, 10)]
    [InlineData(13, 10)]
    [InlineData(5, 5)]
    [InlineData(0, 0)]
    public async Task SeedAsync_AnyCourseCount_EnrollsEachStudentInDistinctCourses(int courses, int expectedPerStudent)
    {
        await LargeDatasetSeeder.SeedAsync(_context, new LargeDatasetOptions(Students: 3, Courses: courses, EnrollmentsPerStudent: 10));

        var pairs = await _context.Enrollments.Select(e => new { e.StudentId, e.CourseId }).ToListAsync();
        pairs.Should().HaveCount(3 * expectedPerStudent);
        pairs.Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public async Task SeedAsync_DefaultCourseCount_KeepsTheSameCoursePattern()
    {
        await LargeDatasetSeeder.SeedAsync(_context, new LargeDatasetOptions(Students: 1, Courses: 500, EnrollmentsPerStudent: 3));

        var codes = await _context.Enrollments
            .Join(_context.Courses, e => e.CourseId, c => c.Id, (_, c) => c.Code)
            .OrderBy(code => code)
            .ToListAsync();
        codes.Should().Equal("LC008", "LC021", "LC034");
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}
