using FluentAssertions;
using SIMS.Domain.Entities;
using SIMS.Infrastructure.Repositories;

namespace SIMS.Tests;

public class SoftDeleteRepositoryTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "sims-softdelete-" + Guid.NewGuid().ToString("N"));
    private readonly CsvRepository<Course> _csv;
    private readonly SoftDeleteRepository<Course> _repository;

    public SoftDeleteRepositoryTests()
    {
        _csv = new CsvRepository<Course>(Path.Combine(_directory, "Course.csv"));
        _repository = new SoftDeleteRepository<Course>(_csv);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory)) Directory.Delete(_directory, recursive: true);
    }

    private static Course NewCourse(string code) => new() { Code = code, Title = "Title", Credits = 3 };

    [Fact]
    public async Task RawCsvRepository_ReturnsSoftDeletedRows_WhichIsWhyTheDecoratorExists()
    {
        var course = NewCourse("A");
        await _csv.AddAsync(course);
        course.IsDeleted = true;
        _csv.Update(course);

        (await _csv.GetAllAsync()).Should().ContainSingle();
        (await _csv.GetByIdAsync(course.Id)).Should().NotBeNull();
    }

    [Fact]
    public async Task GetById_ReturnsNull_ForSoftDeletedEntity()
    {
        var course = NewCourse("A");
        await _repository.AddAsync(course);
        course.IsDeleted = true;
        _repository.Update(course);

        (await _repository.GetByIdAsync(course.Id)).Should().BeNull();
    }

    [Fact]
    public async Task GetById_ReturnsEntity_WhenNotDeleted()
    {
        var course = NewCourse("A");
        await _repository.AddAsync(course);

        (await _repository.GetByIdAsync(course.Id)).Should().NotBeNull();
    }

    [Fact]
    public async Task Writes_ArePassedThroughToTheInnerRepository()
    {
        var course = NewCourse("A");
        await _repository.AddAsync(course);

        (await _csv.GetByIdAsync(course.Id)).Should().NotBeNull();
    }

    [Fact]
    public async Task Remove_StillDeletesPhysically()
    {
        var course = NewCourse("A");
        await _repository.AddAsync(course);

        _repository.Remove(course);

        (await _csv.GetAllAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task Find_ExcludesSoftDeletedRows()
    {
        var live = NewCourse("same");
        var gone = NewCourse("same");
        await _repository.AddRangeAsync(new[] { live, gone });
        gone.IsDeleted = true;
        _repository.Update(gone);

        var found = await _repository.FindAsync(c => c.Code == "same");

        found.Select(c => c.Id).Should().Equal(live.Id);
    }

    [Fact]
    public void Constructor_RejectsNullInner()
    {
        var act = () => new SoftDeleteRepository<Course>(null!);

        act.Should().Throw<ArgumentNullException>();
    }
}
