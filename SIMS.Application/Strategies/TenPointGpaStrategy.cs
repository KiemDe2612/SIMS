using SIMS.Application.Interfaces;
using SIMS.Domain.Entities;

namespace SIMS.Application.Strategies;

public class TenPointGpaStrategy : IGpaCalculationStrategy
{
    public double ToGradePoints(double grade)
    {
        return grade;
    }

    public double CalculateGpa(IEnumerable<Enrollment> enrollments)
    {
        if (enrollments == null) return 0.0;

        double totalWeightedPoints = 0.0;
        int totalCredits = 0;

        foreach (var enrollment in enrollments)
        {
            // Bỏ qua Enrollment có Grade null khi tính.
            if (!enrollment.Grade.HasValue) continue;

            var credits = enrollment.Course?.Credits ?? 0;
            if (credits <= 0) continue;

            var points = ToGradePoints(enrollment.Grade.Value);
            totalWeightedPoints += points * credits;
            totalCredits += credits;
        }

        if (totalCredits == 0) return 0.0;

        return Math.Round(totalWeightedPoints / totalCredits, 2);
    }
}

