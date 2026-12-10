using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SIMS.Domain.Entities;
using SIMS.Infrastructure.Repositories;
using SIMS.Persistence.Data;

namespace SIMS.Tests;

public class CsvDataSeederTests : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly ApplicationDbContext _context;
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "sims-seed-" + Guid.NewGuid().ToString("N"));

    public CsvDataSeederTests()
    {
        _connection.Open();
        _context = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(_connection).Options);
        _context.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
        if (Directory.Exists(_directory)) Directory.Delete(_directory, recursive: true);
    }

    private Department SeedSql()
    {
        var department = new Department { Code = "SE", Name = "Software Engineering" };
        _context.Departments.Add(department);
        _context.Courses.Add(new Course { Code = "PRN211", Title = "Applied Programming", Credits = 3, DepartmentId = department.Id });
        _context.Courses.Add(new Course { Code = "OLD1", Title = "Removed", Credits = 3, DepartmentId = department.Id, IsDeleted = true });
        _context.SaveChanges();
        return department;
    }

    [Fact]
    public async Task EmptyCsvFolder_IsFilledFromSql()
    {
        SeedSql();
        var factory = new CsvRepositoryFactory(_directory);

        var copied = await CsvDataSeeder.CopyFromSqlAsync(_context, factory);

        copied["Department"].Should().Be(1);
        copied["Course"].Should().Be(2); // the soft-deleted row is copied too
        (await factory.Create<Department>().GetAllAsync()).Single().Code.Should().Be("SE");
        File.Exists(Path.Combine(_directory, "Course.csv")).Should().BeTrue();
    }

    [Fact]
    public async Task SoftDeletedRows_AreHiddenFromTheCsvRepositoryAfterTheCopy()
    {
        SeedSql();
        var factory = new CsvRepositoryFactory(_directory);

        await CsvDataSeeder.CopyFromSqlAsync(_context, factory);

        (await factory.Create<Course>().GetAllAsync()).Select(c => c.Code).Should().Equal("PRN211");
    }

    [Fact]
    public async Task SecondRun_DoesNotCopyOrOverwriteAnything()
    {
        SeedSql();
        var factory = new CsvRepositoryFactory(_directory);
        await CsvDataSeeder.CopyFromSqlAsync(_context, factory);

        var course = (await factory.Create<Course>().GetAllAsync()).Single();
        course.Title = "Edited in CSV mode";
        factory.Create<Course>().Update(course);

        var copiedAgain = await CsvDataSeeder.CopyFromSqlAsync(_context, new CsvRepositoryFactory(_directory));

        copiedAgain.Should().BeEmpty();
        (await new CsvRepositoryFactory(_directory).Create<Course>().GetAllAsync()).Single().Title.Should().Be("Edited in CSV mode");
    }
}
