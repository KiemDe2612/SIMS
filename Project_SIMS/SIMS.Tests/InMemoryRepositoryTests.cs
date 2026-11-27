using FluentAssertions;
using SIMS.Domain.Entities;
using SIMS.Tests.Support;

namespace SIMS.Tests;

[Trait("Category", "Unit")]
public class InMemoryRepositoryTests
{
    private readonly FakeUnitOfWork _uow = new();

    [Fact]
    public async Task GetByIdAsync_WhenEntityIsSoftDeleted_ReturnsNull()
    {
        var deleted = TestDataBuilder.Student().WithStudentId("SE00001").Deleted().Build();
        await _uow.Repository<Student>().AddAsync(deleted);

        var result = await _uow.Repository<Student>().GetByIdAsync(deleted.Id);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ExcludesSoftDeletedEntities()
    {
        await _uow.Repository<Student>().AddRangeAsync(new[]
        {
            TestDataBuilder.Student().WithStudentId("SE00001").Build(),
            TestDataBuilder.Student().WithStudentId("SE00002").Deleted().Build()
        });

        var result = await _uow.Repository<Student>().GetAllAsync();

        result.Select(s => s.StudentId).Should().ContainSingle().Which.Should().Be("SE00001");
    }

    [Fact]
    public async Task FindAsync_FiltersByPredicate()
    {
        var department = TestDataBuilder.Department().Build();
        await _uow.Repository<Student>().AddRangeAsync(new[]
        {
            TestDataBuilder.Student().WithStudentId("SE00001").InDepartment(department.Id).Build(),
            TestDataBuilder.Student().WithStudentId("SE00002").Build()
        });

        var result = await _uow.Repository<Student>().FindAsync(s => s.DepartmentId == department.Id);

        result.Should().ContainSingle(s => s.StudentId == "SE00001");
    }

    [Theory]
    [InlineData(1, 2, 2, 5)]
    [InlineData(3, 2, 1, 5)]
    [InlineData(4, 2, 0, 5)]
    public async Task GetPagedAsync_ReturnsRequestedPageAndTotalCount(int page, int pageSize, int expectedItems, int expectedTotal)
    {
        for (var i = 0; i < 5; i++)
        {
            await _uow.Repository<Course>().AddAsync(TestDataBuilder.Course().WithCode($"C{i}").Build());
        }

        var (items, total) = await _uow.Repository<Course>().GetPagedAsync(page, pageSize);

        items.Should().HaveCount(expectedItems);
        total.Should().Be(expectedTotal);
    }

    [Fact]
    public async Task Remove_DeletesEntityFromRepository()
    {
        var course = TestDataBuilder.Course().Build();
        await _uow.Repository<Course>().AddAsync(course);

        _uow.Repository<Course>().Remove(course);

        (await _uow.Repository<Course>().GetAllAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task CompleteAsync_CountsCalls()
    {
        await _uow.CompleteAsync();
        await _uow.CompleteAsync();

        _uow.CompleteCallCount.Should().Be(2);
    }
}
