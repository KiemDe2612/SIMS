using FluentAssertions;
using Moq;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;
using SIMS.Infrastructure.Repositories;

namespace SIMS.Tests;

public class CachingStudentRepositoryTests : IDisposable
{
    private readonly Mock<IGenericRepository<Student>> _innerMock = new();
    private readonly CachingStudentRepository _repository;

    public CachingStudentRepositoryTests()
    {
        CachingStudentRepository.ClearCache();
        _repository = new CachingStudentRepository(_innerMock.Object, TimeSpan.FromMinutes(5));
    }

    public void Dispose()
    {
        CachingStudentRepository.ClearCache();
    }

    [Fact]
    public async Task GetByIdAsync_SecondCall_ReturnsCachedInstanceWithoutCallingInnerAgain()
    {
        var studentId = Guid.NewGuid();
        var student = new Student
        {
            StudentId = "SE11111",
            Address = "123 Campus St"
        };
        typeof(BaseEntity).GetProperty("Id")!.SetValue(student, studentId);

        _innerMock.Setup(r => r.GetByIdAsync(studentId)).ReturnsAsync(student);

        // First call -> misses cache, calls inner
        var firstResult = await _repository.GetByIdAsync(studentId);
        firstResult.Should().Be(student);
        _innerMock.Verify(r => r.GetByIdAsync(studentId), Times.Once);

        // Second call -> hits cache, does not call inner again
        var secondResult = await _repository.GetByIdAsync(studentId);
        secondResult.Should().Be(student);
        _innerMock.Verify(r => r.GetByIdAsync(studentId), Times.Once);
    }

    [Fact]
    public async Task Update_InvalidatesCache_SubsequentGetByIdCallsInnerAgain()
    {
        var studentId = Guid.NewGuid();
        var student = new Student
        {
            StudentId = "SE22222",
            Address = "Original Address"
        };
        typeof(BaseEntity).GetProperty("Id")!.SetValue(student, studentId);

        _innerMock.Setup(r => r.GetByIdAsync(studentId)).ReturnsAsync(student);

        // Populate cache
        await _repository.GetByIdAsync(studentId);
        _innerMock.Verify(r => r.GetByIdAsync(studentId), Times.Once);

        // Update student -> should invalidate cache for this studentId
        student.Address = "Updated Address";
        _repository.Update(student);
        _innerMock.Verify(r => r.Update(student), Times.Once);

        // Subsequent call -> cache was invalidated, so inner must be called again
        var resultAfterUpdate = await _repository.GetByIdAsync(studentId);
        resultAfterUpdate.Should().Be(student);
        _innerMock.Verify(r => r.GetByIdAsync(studentId), Times.Exactly(2));
    }

    [Fact]
    public async Task Remove_InvalidatesCache_SubsequentGetByIdCallsInnerAgain()
    {
        var studentId = Guid.NewGuid();
        var student = new Student { StudentId = "SE33333" };
        typeof(BaseEntity).GetProperty("Id")!.SetValue(student, studentId);

        _innerMock.Setup(r => r.GetByIdAsync(studentId)).ReturnsAsync(student);

        // Populate cache
        await _repository.GetByIdAsync(studentId);
        _innerMock.Verify(r => r.GetByIdAsync(studentId), Times.Once);

        // Remove student -> invalidates cache
        _repository.Remove(student);
        _innerMock.Verify(r => r.Remove(student), Times.Once);

        // Next call fetches from inner
        await _repository.GetByIdAsync(studentId);
        _innerMock.Verify(r => r.GetByIdAsync(studentId), Times.Exactly(2));
    }

    [Fact]
    public async Task AddAsync_InvalidatesCache()
    {
        var studentId = Guid.NewGuid();
        var student = new Student { StudentId = "SE44444" };
        typeof(BaseEntity).GetProperty("Id")!.SetValue(student, studentId);

        _innerMock.Setup(r => r.GetByIdAsync(studentId)).ReturnsAsync(student);

        // AddAsync delegates to inner and invalidates
        await _repository.AddAsync(student);
        _innerMock.Verify(r => r.AddAsync(student), Times.Once);

        await _repository.GetByIdAsync(studentId);
        _innerMock.Verify(r => r.GetByIdAsync(studentId), Times.Once);
    }
}

