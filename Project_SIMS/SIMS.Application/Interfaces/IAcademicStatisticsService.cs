using SIMS.Application.DTOs;

namespace SIMS.Application.Interfaces;

public interface IAcademicStatisticsService
{
    Task<IReadOnlyList<SemesterOption>> GetSemestersAsync();

    /// <summary>Grade summary of one course (all semesters, or only <paramref name="semesterId"/>). Null when the course does not exist.</summary>
    Task<CourseStatistics?> GetCourseStatisticsAsync(Guid courseId, Guid? semesterId = null);

    /// <summary>Grade summary and top <paramref name="topN"/> students of a semester under the given grading scale. Null when the semester does not exist.</summary>
    Task<SemesterStatistics?> GetSemesterStatisticsAsync(Guid semesterId, IGpaCalculationStrategy strategy, int topN = 10);
}
