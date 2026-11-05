using SIMS.Application.Interfaces;
using SIMS.Domain.Entities;

namespace SIMS.Application.Strategies;

public class FourPointGpaStrategy : IGpaCalculationStrategy
{
    // Thang điểm mặc định, cần xác nhận với quy chế đào tạo.
    public double ToGradePoints(double grade)
    {
        if (grade >= 8.5) return 4.0;
        if (grade >= 7.0) return 3.0;
        if (grade >= 5.5) return 2.0;
        if (grade >= 4.0) return 1.0;
        return 0.0;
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

