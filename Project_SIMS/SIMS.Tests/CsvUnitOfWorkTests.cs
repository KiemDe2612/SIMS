using FluentAssertions;
using Moq;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;
using SIMS.Infrastructure.Repositories;

namespace SIMS.Tests;

public class CsvUnitOfWorkTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "sims-uow-" + Guid.NewGuid().ToString("N"));
    private readonly CsvRepositoryFactory _factory;

    public CsvUnitOfWorkTests()
    {
        _factory = new CsvRepositoryFactory(_directory);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory)) Directory.Delete(_directory, recursive: true);
    }

    private static Course NewCourse(string code) => new() { Code = code, Title = "Title", Credits = 3 };

    [Fact]
    public void Repository_ReturnsTheSameInstance_ForTheSameType()
    {
        using var uow = new CsvUnitOfWork(_factory);

        uow.Repository<Course>().Should().BeSameAs(uow.Repository<Course>());
    }

    [Fact]
    public async Task CompleteAsync_ReturnsNumberOfChangesSinceTheLastCall()
    {
        using var uow = new CsvUnitOfWork(_factory);
        await uow.Repository<Course>().AddAsync(NewCourse("A"));
        await uow.Repository<Course>().AddAsync(NewCourse("B"));

        (await uow.CompleteAsync()).Should().Be(2);
        (await uow.CompleteAsync()).Should().Be(0);
    }

    [Fact]
    public async Task AddRange_CountsEveryEntity()
    {
        using var uow = new CsvUnitOfWork(_factory);
        await uow.Repository<Course>().AddRangeAsync(new[] { NewCourse("A"), NewCourse("B"), NewCourse("C") });

        (await uow.CompleteAsync()).Should().Be(3);
    }

    [Fact]
    public async Task Data_IsSharedBetweenUnitsOfWork_BecauseTheFactoryKeepsOneRepositoryPerFile()
    {
        var course = NewCourse("SHARED");
        using (var first = new CsvUnitOfWork(_factory))
        {
            await first.Repository<Course>().AddAsync(course);
            await first.CompleteAsync();
        }

        using var second = new CsvUnitOfWork(_factory);
        var loaded = await second.Repository<Course>().GetByIdAsync(course.Id);

        loaded.Should().NotBeNull();
        File.Exists(Path.Combine(_directory, "Course.csv")).Should().BeTrue();
    }

    [Fact]
    public async Task SoftDeletedRows_AreHidden_ThroughTheUnitOfWork()
    {
        using var uow = new CsvUnitOfWork(_factory);
        var course = NewCourse("A");
        await uow.Repository<Course>().AddAsync(course);
        course.IsDeleted = true;
        uow.Repository<Course>().Update(course);
        await uow.CompleteAsync();

        (await uow.Repository<Course>().GetAllAsync()).Should().BeEmpty();
    }

    [Fact]
    public void NonBaseEntity_UsesTheFallbackUnitOfWork()
    {
        var users = Mock.Of<IGenericRepository<AppUser>>();
        var fallback = new Mock<IUnitOfWork>();
        fallback.Setup(u => u.Repository<AppUser>()).Returns(users);
        using var uow = new CsvUnitOfWork(_factory, fallback.Object);

        uow.Repository<AppUser>().Should().BeSameAs(users);
    }

    [Fact]
    public void NonBaseEntity_WithoutFallback_Throws()
    {
        using var uow = new CsvUnitOfWork(_factory);

        var act = () => uow.Repository<AppUser>();

        act.Should().Throw<NotSupportedException>();
    }

    [Fact]
    public async Task CompleteAsync_AddsTheFallbackChanges()
    {
        var fallback = new Mock<IUnitOfWork>();
        fallback.Setup(u => u.CompleteAsync()).ReturnsAsync(4);
        using var uow = new CsvUnitOfWork(_factory, fallback.Object);
        await uow.Repository<Course>().AddAsync(NewCourse("A"));

        (await uow.CompleteAsync()).Should().Be(5);
    }

    [Fact]
    public void Factory_CanCreate_OnlyForBaseEntities()
    {
        _factory.CanCreate<Student>().Should().BeTrue();
        _factory.CanCreate<AppUser>().Should().BeFalse();
    }

    [Fact]
    public void Factory_Create_ReturnsTheSameRepositoryForTheSameType()
    {
        _factory.Create<Course>().Should().BeSameAs(_factory.Create<Course>());
    }
}
