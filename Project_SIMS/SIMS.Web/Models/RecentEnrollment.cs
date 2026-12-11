namespace SIMS.Web.Models;

/// <summary>One row of the Recent Enrollments table on the dashboard.</summary>
public record RecentEnrollment(string StudentId, string CourseCode, DateTime Date, bool Graded);
