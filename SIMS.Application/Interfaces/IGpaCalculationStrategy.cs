using SIMS.Domain.Entities;

namespace SIMS.Application.Interfaces;

public interface IGpaCalculationStrategy
{
    /// <summary>
    /// Converts a raw grade (usually 10-point scale) to the strategy-specific grade point.
    /// </summary>
    double ToGradePoints(double grade);

    /// <summary>
    /// Calculates the weighted GPA based on course credits from a collection of enrollments.
    /// Enrollments with null Grade are skipped.
    /// </summary>
    double CalculateGpa(IEnumerable<Enrollment> enrollments);
}

