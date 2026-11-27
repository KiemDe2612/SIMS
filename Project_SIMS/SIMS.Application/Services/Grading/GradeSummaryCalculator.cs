using SIMS.Application.DTOs;
using SIMS.Domain.Constants;

namespace SIMS.Application.Services.Grading;

/// <summary>
/// Pure calculation of <see cref="GradeSummary"/>: one pass to collect the graded values, one sort for the median,
/// so the cost is O(n log n) for n enrollments and no query is made per student.
/// </summary>
public static class GradeSummaryCalculator
{
    // Upper bounds are exclusive except for the last bucket, which includes 10.
    private static readonly (string Label, double Lower, double Upper)[] Buckets =
    {
        ("0.0 – 3.9", 0.0, 4.0),
        ("4.0 – 4.9", 4.0, 5.0),
        ("5.0 – 6.4", 5.0, 6.5),
        ("6.5 – 7.9", 6.5, 8.0),
        ("8.0 – 8.9", 8.0, 9.0),
        ("9.0 – 10", 9.0, double.PositiveInfinity)
    };

    public static GradeSummary Calculate(IEnumerable<double?> grades)
    {
        var enrolled = 0;
        var graded = new List<double>();
        foreach (var grade in grades)
        {
            enrolled++;
            if (grade.HasValue) graded.Add(grade.Value);
        }

        var distribution = Buckets
            .Select(b => new GradeBucket(b.Label, graded.Count(g => g >= b.Lower && g < b.Upper)))
            .ToList();

        if (graded.Count == 0)
        {
            return new GradeSummary(enrolled, 0, null, null, null, null, null, distribution);
        }

        graded.Sort();
        var middle = graded.Count / 2;
        var median = graded.Count % 2 == 1 ? graded[middle] : (graded[middle - 1] + graded[middle]) / 2.0;
        var passed = graded.Count(g => g >= AppConstants.MinimumPassingGrade);

        return new GradeSummary(
            enrolled,
            graded.Count,
            Math.Round(graded.Average(), 2),
            Math.Round(median, 2),
            graded[0],
            graded[^1],
            Math.Round(passed / (double)graded.Count, 4),
            distribution);
    }
}
