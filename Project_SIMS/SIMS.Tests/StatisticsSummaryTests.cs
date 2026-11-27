using FluentAssertions;
using SIMS.Application.Services.Grading;

namespace SIMS.Tests;

[Trait("Category", "Unit")]
public class StatisticsSummaryTests
{
    [Fact]
    public void Calculate_HandComputedDataset_MatchesExpectedValues()
    {
        // Grades: 10, 8, 6, 4 and one ungraded enrollment.
        // Average = (10 + 8 + 6 + 4) / 4 = 7.0; median = (6 + 8) / 2 = 7.0; min 4, max 10.
        // Passing (>= 5.0): 10, 8, 6 => 3 of 4 = 75 %.
        // Buckets: 4 -> [4,5), 6 -> [5,6.5), 8 -> [8,9), 10 -> [9,10].
        var summary = GradeSummaryCalculator.Calculate(new double?[] { 10, 8, 6, 4, null });

        summary.EnrolledCount.Should().Be(5);
        summary.GradedCount.Should().Be(4);
        summary.Average.Should().Be(7.0);
        summary.Median.Should().Be(7.0);
        summary.Min.Should().Be(4);
        summary.Max.Should().Be(10);
        summary.PassRate.Should().Be(0.75);
        summary.Distribution.Select(b => b.Count).Should().Equal(0, 1, 1, 0, 1, 1);
    }

    [Fact]
    public void Calculate_OddCount_MedianIsTheMiddleValue()
    {
        var summary = GradeSummaryCalculator.Calculate(new double?[] { 9, 1, 5 });

        summary.Median.Should().Be(5);
    }

    [Fact]
    public void Calculate_EmptyInput_HasNoStatisticsAndZeroBuckets()
    {
        var summary = GradeSummaryCalculator.Calculate(Array.Empty<double?>());

        summary.EnrolledCount.Should().Be(0);
        summary.Average.Should().BeNull();
        summary.PassRate.Should().BeNull();
        summary.Distribution.Should().OnlyContain(b => b.Count == 0);
    }

    [Fact]
    public void Calculate_AllGradesNull_CountsEnrollmentsButNoStatistics()
    {
        var summary = GradeSummaryCalculator.Calculate(new double?[] { null, null, null });

        summary.EnrolledCount.Should().Be(3);
        summary.GradedCount.Should().Be(0);
        summary.Average.Should().BeNull();
        summary.Median.Should().BeNull();
    }

    [Theory]
    [InlineData(3.9, 0)]
    [InlineData(4.0, 1)]
    [InlineData(4.9, 1)]
    [InlineData(5.0, 2)]
    [InlineData(6.4, 2)]
    [InlineData(6.5, 3)]
    [InlineData(8.0, 4)]
    [InlineData(9.0, 5)]
    [InlineData(10.0, 5)]
    public void Calculate_Boundaries_FallIntoTheDocumentedBucket(double grade, int expectedBucket)
    {
        var summary = GradeSummaryCalculator.Calculate(new double?[] { grade });

        summary.Distribution.Select(b => b.Count).Should().Equal(Enumerable.Range(0, 6).Select(i => i == expectedBucket ? 1 : 0));
    }

    [Fact]
    public void Calculate_PassRateAtExactlyFive_CountsAsPass()
    {
        GradeSummaryCalculator.Calculate(new double?[] { 5.0, 4.99 }).PassRate.Should().Be(0.5);
    }
}
