namespace SIMS.Application.Interfaces;

/// <summary>One course result used in a GPA calculation. <paramref name="Grade"/> is on the 10-point scale; null means not graded yet.</summary>
public record GradeItem(string CourseCode, string CourseTitle, int Credits, Guid SemesterId, double? Grade);

/// <summary>GPA of one semester together with the cumulative CPA, both expressed in the named grading scale.</summary>
public record GpaCalculationResult(
    double Gpa, 
    double Cpa, 
    int SemesterCredits, 
    int TotalCumulativeCredits, 
    string AcademicStatus, 
    string ScaleName
);

/// <summary>A grading scale. New scales are added as new classes, so existing ones stay unchanged.</summary>
public interface IGpaCalculationStrategy
{
    /// <summary>Display name of the scale.</summary>
    string ScaleName { get; }
    
    /// <summary>
    /// Converts a grade on the 10-point scale to this strategy's scale.
    /// </summary>
    double ConvertGrade(double gradeOn10Scale);

    /// <summary>
    /// Credit-weighted GPA of one semester. Ungraded and zero-credit courses are ignored.
    /// </summary>
    double CalculateGpa(IEnumerable<GradeItem> semesterGrades);

    /// <summary>
    /// Cumulative CPA over every course taken.
    /// </summary>
    double CalculateCpa(IEnumerable<GradeItem> allGrades);

    /// <summary>
    /// Academic standing for a CPA expressed in this strategy's scale.
    /// </summary>
    string DetermineAcademicStatus(double cpa);
}

