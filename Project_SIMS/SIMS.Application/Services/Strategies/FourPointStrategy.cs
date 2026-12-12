using SIMS.Application.Interfaces;

namespace SIMS.Application.Services.Strategies;

/// <summary>Maps 10-point grades to 4.0 grade points (A to F). Status thresholds: 3.6, 3.2, 2.5 and 2.0.</summary>
public class FourPointStrategy : IGpaCalculationStrategy
{
    /// <inheritdoc />
    public string ScaleName => "4.0 Scale";

    /// <inheritdoc />
    public double ConvertGrade(double gradeOn10Scale)
    {
        return gradeOn10Scale switch
        {
            >= 8.5 => 4.0, // A
            >= 7.0 => 3.0, // B
            >= 5.5 => 2.0, // C
            >= 4.0 => 1.0, // D
            _ => 0.0       // F
        };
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
            >= 3.6 => "Excellent",
            >= 3.2 => "Good",
            >= 2.5 => "Fairly Good",
            >= 2.0 => "Average",
            _ => "Poor/Probation"
        };
    }
}

