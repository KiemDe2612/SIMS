namespace SIMS.Application.DTOs;

/// <summary>Number of grades that fall into one fixed score range, e.g. "5.0 – 6.4".</summary>
public record GradeBucket(string Label, int Count);

/// <summary>
/// Summary of a set of grades on the 10-point scale. Average, median, min, max and pass rate are null when nobody has a grade yet.
/// Pass rate is a fraction between 0 and 1.
/// </summary>
public record GradeSummary(
    int EnrolledCount,
    int GradedCount,
    double? Average,
    double? Median,
    double? Min,
    double? Max,
    double? PassRate,
    IReadOnlyList<GradeBucket> Distribution);

/// <summary>Grade summary of one course, optionally limited to one semester.</summary>
public record CourseStatistics(Guid CourseId, string CourseCode, string CourseTitle, Guid? SemesterId, GradeSummary Summary);

/// <summary>A student in the ranking. Students with the same GPA share a rank (1, 2, 2, 4).</summary>
public record RankedStudent(int Rank, string StudentCode, string StudentName, double Gpa, int Credits);

/// <summary>Whole-semester summary plus the best students under the chosen grading scale.</summary>
public record SemesterStatistics(Guid SemesterId, string SemesterName, string ScaleName, GradeSummary Summary, IReadOnlyList<RankedStudent> TopStudents);

public record SemesterOption(Guid Id, string Name, bool IsActive);

/// <summary>Event raised after a batch of grades was imported for a course.</summary>
public record GradesImportedEvent(Guid CourseId, string CourseCode, string ActorUserId, int GradesUpdated, DateTime OccurredAtUtc);
