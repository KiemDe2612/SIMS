using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;
using SIMS.Infrastructure.Repositories;
using SIMS.Persistence.Data;
using SIMS.Persistence.Repositories;

namespace SIMS.Tests;

/// <summary>
/// Contract (Liskov Substitution) tests: every <see cref="IGenericRepository{T}"/> implementation used by SIMS
/// must satisfy the same behaviour, so the application services work unchanged whichever storage is configured.
/// The derived classes below run exactly the same tests against the EF repository and the CSV repository.
/// </summary>
public abstract class GenericRepositoryContractTests : IDisposable
{
    protected abstract IGenericRepository<Course> Repository { get; }

    /// <summary>Commits pending changes (EF needs SaveChanges; the CSV repository writes immediately).</summary>
    protected abstract Task SaveAsync();

    public virtual void Dispose()
    {
    }

    /// <summary>Department the test courses belong to. EF with a relational database enforces this foreign key.</summary>
    protected virtual Guid DepartmentId => Guid.Empty;

    protected Course NewCourse(string code) => new()
    {
        Code = code,
        Title = "Title " + code,
        Credits = 3,
        DepartmentId = DepartmentId
    };

    [Fact]
    public async Task AddedEntity_IsFoundById()
    {
        var course = NewCourse("PRN211");
        await Repository.AddAsync(course);
        await SaveAsync();

        var loaded = await Repository.GetByIdAsync(course.Id);

        loaded.Should().NotBeNull();
        loaded!.Code.Should().Be("PRN211");
    }

    [Fact]
    public async Task GetAll_ReturnsEveryAddedEntity()
    {
        await Repository.AddRangeAsync(new[] { NewCourse("A"), NewCourse("B"), NewCourse("C") });
        await SaveAsync();

        var all = await Repository.GetAllAsync();

        all.Select(c => c.Code).Should().BeEquivalentTo(new[] { "A", "B", "C" });
    }

    [Fact]
    public async Task Find_ReturnsOnlyMatchingEntities()
    {
        await Repository.AddRangeAsync(new[] { NewCourse("A"), NewCourse("B"), NewCourse("A") });
        await SaveAsync();

        var found = await Repository.FindAsync(c => c.Code == "A");

        found.Should().HaveCount(2);
        found.Should().OnlyContain(c => c.Code == "A");
    }

    [Fact]
    public async Task Update_PersistsChangedValues()
    {
        var course = NewCourse("A");
        await Repository.AddAsync(course);
        await SaveAsync();

        course.Title = "Renamed";
        Repository.Update(course);
        await SaveAsync();

        (await Repository.GetAllAsync()).Single().Title.Should().Be("Renamed");
    }

    [Fact]
    public async Task Remove_DeletesTheEntity()
    {
        var keep = NewCourse("keep");
        var drop = NewCourse("drop");
        await Repository.AddRangeAsync(new[] { keep, drop });
        await SaveAsync();

        Repository.Remove(drop);
        await SaveAsync();

        (await Repository.GetAllAsync()).Select(c => c.Code).Should().Equal("keep");
    }

    [Fact]
    public async Task GetPaged_ReturnsTheRequestedPageAndTheTotalOfMatchingRows()
    {
        await Repository.AddRangeAsync(Enumerable.Range(1, 7).Select(i => NewCourse("C" + i)));
        await Repository.AddRangeAsync(new[] { NewCourse("X1"), NewCourse("X2") });
        await SaveAsync();

        var (items, total) = await Repository.GetPagedAsync(2, 3, c => c.Code.StartsWith("C"));

        total.Should().Be(7);
        items.Should().HaveCount(3);
        items.Should().OnlyContain(c => c.Code.StartsWith("C"));
    }

    [Fact]
    public async Task GetPaged_PagesDoNotOverlapAndCoverEveryRow()
    {
        await Repository.AddRangeAsync(Enumerable.Range(1, 10).Select(i => NewCourse("C" + i)));
        await SaveAsync();

        var seen = new List<Guid>();
        for (var page = 1; page <= 4; page++)
        {
            var (items, total) = await Repository.GetPagedAsync(page, 3);
            total.Should().Be(10);
            seen.AddRange(items.Select(c => c.Id));
        }

        seen.Should().OnlyHaveUniqueItems();
        seen.Should().HaveCount(10);
    }

    [Fact]
    public async Task GetPaged_HidesSoftDeletedEntities()
    {
        var visible = NewCourse("visible");
        var deleted = NewCourse("deleted");
        await Repository.AddRangeAsync(new[] { visible, deleted });
        await SaveAsync();

        deleted.IsDeleted = true;
        Repository.Update(deleted);
        await SaveAsync();

        var (items, total) = await Repository.GetPagedAsync(1, 10);

        total.Should().Be(1);
        items.Select(c => c.Code).Should().Equal("visible");
    }

    [Fact]
    public async Task SoftDeletedEntities_AreHiddenFromGetAllAndFind()
    {
        var visible = NewCourse("visible");
        var deleted = NewCourse("deleted");
        await Repository.AddRangeAsync(new[] { visible, deleted });
        await SaveAsync();

        // This is how StudentService.DeleteStudentAsync performs a soft delete.
        deleted.IsDeleted = true;
        Repository.Update(deleted);
        await SaveAsync();

        (await Repository.GetAllAsync()).Select(c => c.Code).Should().Equal("visible");
        (await Repository.FindAsync(c => c.Code == "deleted")).Should().BeEmpty();
    }
}

/// <summary>Runs the contract against the EF Core repository (in-memory SQLite, global query filter on Course).</summary>
public class EfGenericRepositoryContractTests : GenericRepositoryContractTests
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly ApplicationDbContext _context;
    private readonly GenericRepository<Course> _repository;

    public EfGenericRepositoryContractTests()
    {
        _connection.Open();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;
        _context = new ApplicationDbContext(options);
        _context.Database.EnsureCreated();

        var department = new Department { Code = "SE", Name = "Software Engineering" };
        _context.Departments.Add(department);
        _context.SaveChanges();
        _departmentId = department.Id;

        _repository = new GenericRepository<Course>(_context);
    }

    private readonly Guid _departmentId;

    protected override Guid DepartmentId => _departmentId;

    protected override IGenericRepository<Course> Repository => _repository;

    protected override Task SaveAsync() => _context.SaveChangesAsync();

    public override void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}

/// <summary>Runs the same contract against the CSV repository wrapped in the soft-delete decorator.</summary>
public class CsvGenericRepositoryContractTests : GenericRepositoryContractTests
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "sims-contract-" + Guid.NewGuid().ToString("N"));
    private readonly IGenericRepository<Course> _repository;

    public CsvGenericRepositoryContractTests()
    {
        _repository = new SoftDeleteRepository<Course>(
            new CsvRepository<Course>(Path.Combine(_directory, "Course.csv")));
    }

    protected override IGenericRepository<Course> Repository => _repository;

    protected override Task SaveAsync() => Task.CompletedTask;

    public override void Dispose()
    {
        if (Directory.Exists(_directory)) Directory.Delete(_directory, recursive: true);
    }
}
