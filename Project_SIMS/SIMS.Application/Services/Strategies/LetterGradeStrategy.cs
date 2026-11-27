using SIMS.Application.Interfaces;

namespace SIMS.Application.Services.Strategies;

/// <summary>
/// Letter scale (A, B+, B, C+, C, D+, D, F) mapped to grade points on a 4.0 scale.
/// Added as a new class: the existing strategies are not modified (Open/Closed Principle).
/// </summary>
public class LetterGradeStrategy : IGpaCalculationStrategy
{
    private static readonly (double MinGrade, string Letter, double Points)[] Table =
    {
        (9.0, "A", 4.0),
        (8.0, "B+", 3.5),
        (7.0, "B", 3.0),
        (6.0, "C+", 2.5),
        (5.0, "C", 2.0),
        (4.5, "D+", 1.5),
        (4.0, "D", 1.0)
    };

    public string ScaleName => "Thang điểm chữ (A–F, quy đổi thang 4)";

    /// <summary>Returns the letter for a grade on the 10-point scale; grades below 4.0 are "F".</summary>
    public string ToLetter(double gradeOn10Scale)
    {
        foreach (var row in Table)
        {
            if (gradeOn10Scale >= row.MinGrade) return row.Letter;
        }
        return "F";
    }

    public double ConvertGrade(double gradeOn10Scale)
    {
        foreach (var row in Table)
        {
            if (gradeOn10Scale >= row.MinGrade) return row.Points;
        }
        return 0.0;
    }

    public double CalculateGpa(IEnumerable<GradeItem> semesterGrades)
    {
        var valid = semesterGrades.Where(g => g.Grade.HasValue && g.Credits > 0).ToList();
        var credits = valid.Sum(g => g.Credits);
        if (credits == 0) return 0.0;

        var weightedPoints = valid.Sum(g => ConvertGrade(g.Grade!.Value) * g.Credits);
        return Math.Round(weightedPoints / credits, 2);
    }

    public double CalculateCpa(IEnumerable<GradeItem> allGrades) => CalculateGpa(allGrades);

    public string DetermineAcademicStatus(double cpa) => cpa switch
    {
        >= 3.6 => "Xuất sắc (Excellent)",
        >= 3.2 => "Giỏi (Good)",
        >= 2.5 => "Khá (Fairly Good)",
        >= 2.0 => "Trung bình (Average)",
        _ => "Yếu (Poor/Probation)"
    };
}
