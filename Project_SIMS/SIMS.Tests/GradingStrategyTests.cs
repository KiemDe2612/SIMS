using FluentAssertions;
using SIMS.Application.Interfaces;
using SIMS.Application.Services.Strategies;

namespace SIMS.Tests;

/// <summary>Boundary tables for the three grading strategies. The new LetterGradeStrategy is added without touching the others (OCP).</summary>
[Trait("Category", "Unit")]
public class GradingStrategyTests
{
    [Theory]
    [InlineData(0.0, 0.0)]
    [InlineData(4.0, 4.0)]
    [InlineData(5.0, 5.0)]
    [InlineData(8.5, 8.5)]
    [InlineData(10.0, 10.0)]
    [InlineData(-3.0, 0.0)]
    [InlineData(12.0, 10.0)]
    public void TenPointStrategy_ConvertGrade_ClampsToZeroAndTen(double grade, double expected)
    {
        new TenPointStrategy().ConvertGrade(grade).Should().Be(expected);
    }

    [Theory]
    [InlineData(0.0, 0.0)]
    [InlineData(3.99, 0.0)]
    [InlineData(4.0, 1.0)]
    [InlineData(5.0, 1.0)]
    [InlineData(5.5, 2.0)]
    [InlineData(7.0, 3.0)]
    [InlineData(8.5, 4.0)]
    [InlineData(10.0, 4.0)]
    [InlineData(-1.0, 0.0)]
    [InlineData(11.0, 4.0)]
    public void FourPointStrategy_ConvertGrade_FollowsBoundaryTable(double grade, double expected)
    {
        new FourPointStrategy().ConvertGrade(grade).Should().Be(expected);
    }

    [Theory]
    [InlineData(0.0, 0.0, "F")]
    [InlineData(3.99, 0.0, "F")]
    [InlineData(4.0, 1.0, "D")]
    [InlineData(4.5, 1.5, "D+")]
    [InlineData(5.0, 2.0, "C")]
    [InlineData(6.0, 2.5, "C+")]
    [InlineData(7.0, 3.0, "B")]
    [InlineData(8.0, 3.5, "B+")]
    [InlineData(8.5, 3.5, "B+")]
    [InlineData(9.0, 4.0, "A")]
    [InlineData(10.0, 4.0, "A")]
    [InlineData(-2.0, 0.0, "F")]
    [InlineData(15.0, 4.0, "A")]
    public void LetterGradeStrategy_ConvertGradeAndLetter_FollowBoundaryTable(double grade, double expectedPoints, string expectedLetter)
    {
        var strategy = new LetterGradeStrategy();

        strategy.ConvertGrade(grade).Should().Be(expectedPoints);
        strategy.ToLetter(grade).Should().Be(expectedLetter);
    }

    public static IEnumerable<object[]> AllStrategies() => new[]
    {
        new object[] { new TenPointStrategy() },
        new object[] { new FourPointStrategy() },
        new object[] { new LetterGradeStrategy() }
    };

    [Theory]
    [MemberData(nameof(AllStrategies))]
    public void CalculateGpa_NullGradesAndNoCredits_AreIgnored(IGpaCalculationStrategy strategy)
    {
        var items = new[]
        {
            new GradeItem("A", "A", 3, Guid.Empty, null),
            new GradeItem("B", "B", 0, Guid.Empty, 9.0)
        };

        strategy.CalculateGpa(items).Should().Be(0.0);
        strategy.CalculateGpa(Array.Empty<GradeItem>()).Should().Be(0.0);
    }

    [Fact]
    public void LetterGradeStrategy_CalculateGpa_IsCreditWeighted()
    {
        // 3 credits at 9.0 (A = 4.0) and 1 credit at 5.0 (C = 2.0): (3*4.0 + 1*2.0) / 4 = 3.5
        var items = new[]
        {
            new GradeItem("X", "X", 3, Guid.Empty, 9.0),
            new GradeItem("Y", "Y", 1, Guid.Empty, 5.0)
        };

        new LetterGradeStrategy().CalculateGpa(items).Should().Be(3.5);
    }

    [Theory]
    [InlineData(3.6, "Excellent")]
    [InlineData(3.2, "Good")]
    [InlineData(2.5, "Fairly Good")]
    [InlineData(2.0, "Average")]
    [InlineData(1.99, "Poor/Probation")]
    public void LetterGradeStrategy_DetermineAcademicStatus_UsesFourPointThresholds(double cpa, string expected)
    {
        new LetterGradeStrategy().DetermineAcademicStatus(cpa).Should().Be(expected);
    }

    [Theory]
    [InlineData(9.0, "Excellent")]
    [InlineData(8.99, "Good")]
    [InlineData(8.0, "Good")]
    [InlineData(7.99, "Fairly Good")]
    [InlineData(7.0, "Fairly Good")]
    [InlineData(6.99, "Average")]
    [InlineData(5.0, "Average")]
    [InlineData(4.99, "Poor/Probation")]
    public void TenPointStrategy_DetermineAcademicStatus_UsesTenPointThresholds(double cpa, string expected)
    {
        // Arrange
        var strategy = new TenPointStrategy();

        // Act
        var status = strategy.DetermineAcademicStatus(cpa);

        // Assert
        status.Should().Be(expected);
    }

    [Theory]
    [InlineData(3.6, "Excellent")]
    [InlineData(3.59, "Good")]
    [InlineData(3.2, "Good")]
    [InlineData(3.19, "Fairly Good")]
    [InlineData(2.5, "Fairly Good")]
    [InlineData(2.49, "Average")]
    [InlineData(2.0, "Average")]
    [InlineData(1.99, "Poor/Probation")]
    public void FourPointStrategy_DetermineAcademicStatus_UsesFourPointThresholds(double cpa, string expected)
    {
        // Arrange
        var strategy = new FourPointStrategy();

        // Act
        var status = strategy.DetermineAcademicStatus(cpa);

        // Assert
        status.Should().Be(expected);
    }
}
