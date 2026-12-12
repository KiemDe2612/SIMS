using SIMS.Application.Interfaces;

namespace SIMS.Application.Services.Strategies;

/// <summary>Keeps grades on the 10-point scale, limited to 0-10. Status thresholds: 9.0, 8.0, 7.0 and 5.0.</summary>
public class TenPointStrategy : IGpaCalculationStrategy
{
    /// <inheritdoc />
    public string ScaleName => "10-Point Scale";

    /// <inheritdoc />
    public double ConvertGrade(double gradeOn10Scale)
    {
        return Math.Round(Math.Clamp(gradeOn10Scale, 0.0, 10.0), 2);
    }

    /// <inheritdoc />
    public double CalculateGpa(IEnumerable<GradeItem> semesterGrades)
    {
        var validGrades = semesterGrades.Where(g => g.Grade.HasValue && g.Credits > 0).ToList();
        if (!validGrades.Any()) return 0.0;

        double totalWeightedPoints = validGrades.Sum(g => ConvertGrade(g.Grade!.Value) * g.Credits);
        int totalCredits = validGrades.Sum(g => g.Credits);

        return totalCredits > 0 ? Math.Round(totalWeightedPoints / totalCredits, 2) : 0.0;
    }

    /// <inheritdoc />
    public double CalculateCpa(IEnumerable<GradeItem> allGrades)
    {
        return CalculateGpa(allGrades);
    }

    /// <inheritdoc />
    public string DetermineAcademicStatus(double cpa)
    {
        return cpa switch
        {
            >= 9.0 => "Excellent",
            >= 8.0 => "Good",
            >= 7.0 => "Fairly Good",
            >= 5.0 => "Average",
            _ => "Poor/Probation"
        };
    }
}

