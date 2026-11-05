using FluentAssertions;
using SIMS.Application.Strategies;
using SIMS.Domain.Entities;

namespace SIMS.Tests;

public class GpaCalculationStrategyTests
{
    private readonly FourPointGpaStrategy _fourPointStrategy = new();
    private readonly TenPointGpaStrategy _tenPointStrategy = new();

    [Theory]
    [InlineData(10.0, 4.0)]
    [InlineData(8.5, 4.0)]
    [InlineData(8.49, 3.0)]
    [InlineData(7.0, 3.0)]
    [InlineData(6.99, 2.0)]
    [InlineData(5.5, 2.0)]
    [InlineData(5.49, 1.0)]
    [InlineData(4.0, 1.0)]
    [InlineData(3.99, 0.0)]
    [InlineData(0.0, 0.0)]
    public void FourPointGpaStrategy_ToGradePoints_HandlesBoundaryValues(double rawGrade, double expectedPoints)
    {
        var points = _fourPointStrategy.ToGradePoints(rawGrade);
        points.Should().Be(expectedPoints);
    }

    [Theory]
    [InlineData(10.0, 10.0)]
    [InlineData(7.5, 7.5)]
    [InlineData(0.0, 0.0)]
    public void TenPointGpaStrategy_ToGradePoints_ReturnsExactGrade(double rawGrade, double expectedPoints)
    {
        var points = _tenPointStrategy.ToGradePoints(rawGrade);
        points.Should().Be(expectedPoints);
    }

    [Fact]
    public void CalculateGpa_EmptyList_ReturnsZero()
    {
        var gpa = _fourPointStrategy.CalculateGpa(Enumerable.Empty<Enrollment>());
        gpa.Should().Be(0.0);
    }

    [Fact]
    public void CalculateGpa_NullList_ReturnsZero()
    {
        var gpa = _fourPointStrategy.CalculateGpa(null!);
        gpa.Should().Be(0.0);
    }

    [Fact]
    public void CalculateGpa_SkipsEnrollmentsWithNullGrade()
    {
        var enrollments = new[]
        {
            new Enrollment
            {
                Grade = null,
                Course = new Course { Credits = 3 }
            },
            new Enrollment
            {
                Grade = 8.5,
                Course = new Course { Credits = 3 }
            }
        };

        var gpa = _fourPointStrategy.CalculateGpa(enrollments);
        gpa.Should().Be(4.0);
    }

    [Fact]
    public void FourPointGpaStrategy_CalculateGpa_CalculatesCorrectWeightedGpa()
    {
        // Course 1: Grade 8.5 (4.0 pts) x 3 credits = 12.0
        // Course 2: Grade 7.0 (3.0 pts) x 2 credits = 6.0
        // Course 3: Grade 5.5 (2.0 pts) x 3 credits = 6.0
        // Total points = 24.0, Total credits = 8 -> GPA = 3.0
        var enrollments = new[]
        {
            new Enrollment { Grade = 8.5, Course = new Course { Credits = 3 } },
            new Enrollment { Grade = 7.0, Course = new Course { Credits = 2 } },
            new Enrollment { Grade = 5.5, Course = new Course { Credits = 3 } }
        };

        var gpa = _fourPointStrategy.CalculateGpa(enrollments);
        gpa.Should().Be(3.0);
    }

    [Fact]
    public void TenPointGpaStrategy_CalculateGpa_CalculatesCorrectWeightedGpa()
    {
        // Course 1: Grade 9.0 x 3 credits = 27.0
        // Course 2: Grade 7.0 x 1 credit = 7.0
        // Total points = 34.0, Total credits = 4 -> GPA = 8.5
        var enrollments = new[]
        {
            new Enrollment { Grade = 9.0, Course = new Course { Credits = 3 } },
            new Enrollment { Grade = 7.0, Course = new Course { Credits = 1 } }
        };

        var gpa = _tenPointStrategy.CalculateGpa(enrollments);
        gpa.Should().Be(8.5);
    }
}

