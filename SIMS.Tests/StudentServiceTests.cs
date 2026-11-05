using FluentAssertions;
using Moq;
using SIMS.Application.Services;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;

namespace SIMS.Tests;

public class StudentServiceTests
{
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IGenericRepository<Student>> _students = new();

    public StudentServiceTests()
    {
        _uow.Setup(u => u.Repository<Student>()).Returns(_students.Object);
        _uow.Setup(u => u.CompleteAsync()).ReturnsAsync(1);
    }

    [Fact]
    public async Task DeleteStudent_PerformsSoftDelete_SetsIsDeletedTrue_AndDoesNotCallRemove()
    {
        var studentId = Guid.NewGuid();
        var student = new Student
        {
            StudentId = "SE12345",
            IsDeleted = false
        };
        typeof(BaseEntity).GetProperty("Id")!.SetValue(student, studentId);

        _students.Setup(r => r.GetByIdAsync(studentId)).ReturnsAsync(student);

        var service = new StudentService(_uow.Object);

        var result = await service.DeleteStudentAsync(studentId);

        result.Should().BeTrue();
        student.IsDeleted.Should().BeTrue();
        _students.Verify(r => r.Update(student), Times.Once);
        _students.Verify(r => r.Remove(It.IsAny<Student>()), Times.Never);
        _uow.Verify(u => u.CompleteAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteStudent_StudentNotFound_ReturnsFalse_AndDoesNotCallUpdateOrComplete()
    {
        var studentId = Guid.NewGuid();
        _students.Setup(r => r.GetByIdAsync(studentId)).ReturnsAsync((Student?)null);

        var service = new StudentService(_uow.Object);

        var result = await service.DeleteStudentAsync(studentId);

        result.Should().BeFalse();
        _students.Verify(r => r.Update(It.IsAny<Student>()), Times.Never);
        _students.Verify(r => r.Remove(It.IsAny<Student>()), Times.Never);
        _uow.Verify(u => u.CompleteAsync(), Times.Never);
    }
}
