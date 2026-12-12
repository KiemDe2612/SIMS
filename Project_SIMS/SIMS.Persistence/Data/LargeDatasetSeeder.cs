using Microsoft.EntityFrameworkCore;
using SIMS.Domain.Constants;
using SIMS.Domain.Entities;

namespace SIMS.Persistence.Data;

/// <summary>Sizes of the generated data set. Defaults match the assignment: 10,000 students, 500 courses, 100,000 enrollments.</summary>
public record LargeDatasetOptions(int Students = 10_000, int Courses = 500, int EnrollmentsPerStudent = 10);

/// <summary>
/// Generates a large, deterministic data set for performance and paging demos.
/// Same seed => same data. Idempotent: students and courses that already exist are skipped.
/// Generated students use ids LD00001.. and courses LC001.., and have accounts without passwords.
/// </summary>
public static class LargeDatasetSeeder
{
    public const int RandomSeed = 12345;
    public const string StudentIdPrefix = "LD";
    public const string CourseCodePrefix = "LC";

    private const int PreferredCourseStep = 13;

    /// <summary>
    /// Adds the missing generated courses, students and enrollments. A student is never enrolled in the same course
    /// twice, so with fewer courses than requested enrollments each student gets one enrollment per course.
    /// </summary>
    /// <exception cref="InvalidOperationException">There is no department or semester yet.</exception>
    public static async Task SeedAsync(ApplicationDbContext context, LargeDatasetOptions options, CancellationToken cancellationToken = default)
    {
        var departments = await context.Departments.OrderBy(d => d.Code).ToListAsync(cancellationToken);
        var semesters = await context.Semesters.OrderBy(s => s.Name).ToListAsync(cancellationToken);
        if (departments.Count == 0 || semesters.Count == 0)
        {
            throw new InvalidOperationException("Departments and semesters must exist before seeding the large data set.");
        }

        var autoDetect = context.ChangeTracker.AutoDetectChangesEnabled;
        context.ChangeTracker.AutoDetectChangesEnabled = false;
        try
        {
            var courseIds = await SeedCoursesAsync(context, options, departments, cancellationToken);
            await SeedStudentsAndEnrollmentsAsync(context, options, departments, semesters, courseIds, cancellationToken);
        }
        finally
        {
            context.ChangeTracker.AutoDetectChangesEnabled = autoDetect;
        }
    }

    private static async Task<List<Guid>> SeedCoursesAsync(ApplicationDbContext context, LargeDatasetOptions options, List<Department> departments, CancellationToken ct)
    {
        var existingCodes = (await context.Courses.Where(c => c.Code.StartsWith(CourseCodePrefix)).Select(c => c.Code).ToListAsync(ct)).ToHashSet();
        var created = new List<Course>();
        for (var i = 1; i <= options.Courses; i++)
        {
            var code = $"{CourseCodePrefix}{i:D3}";
            if (existingCodes.Contains(code)) continue;
            created.Add(new Course
            {
                Code = code,
                Title = $"Generated course {i}",
                Description = "Generated for performance testing",
                Credits = 2 + i % 3,
                DepartmentId = departments[i % departments.Count].Id
            });
        }

        foreach (var batch in created.Chunk(ImportConstants.BatchSize))
        {
            context.Courses.AddRange(batch);
            await context.SaveChangesAsync(ct);
            context.ChangeTracker.Clear();
        }

        // Course order is by code so the enrollment pattern below is deterministic across runs.
        return await context.Courses.Where(c => c.Code.StartsWith(CourseCodePrefix)).OrderBy(c => c.Code).Select(c => c.Id).ToListAsync(ct);
    }

    private static async Task SeedStudentsAndEnrollmentsAsync(
        ApplicationDbContext context, LargeDatasetOptions options, List<Department> departments,
        List<Semester> semesters, List<Guid> courseIds, CancellationToken ct)
    {
        var random = new Random(RandomSeed);
        var courseStep = CoprimeStep(courseIds.Count);
        var coursesPerStudent = Math.Min(options.EnrollmentsPerStudent, courseIds.Count);
        var existingIds = (await context.Students.Where(s => s.StudentId.StartsWith(StudentIdPrefix)).Select(s => s.StudentId).ToListAsync(ct)).ToHashSet();

        for (var start = 1; start <= options.Students; start += ImportConstants.BatchSize)
        {
            var users = new List<AppUser>();
            var students = new List<Student>();
            var enrollments = new List<Enrollment>();
            var end = Math.Min(start + ImportConstants.BatchSize - 1, options.Students);

            for (var i = start; i <= end; i++)
            {
                // Draw the random numbers for every student, even skipped ones, so a re-run produces identical data.
                var birthDay = random.Next(0, 365 * 5);
                var grades = Enumerable.Range(0, options.EnrollmentsPerStudent).Select(_ => (Graded: random.NextDouble() < 0.85, Grade: random.Next(0, 101) / 10.0)).ToArray();

                var studentCode = $"{StudentIdPrefix}{i:D5}";
                if (existingIds.Contains(studentCode)) continue;

                var email = $"{studentCode.ToLowerInvariant()}@sims.local";
                var user = new AppUser
                {
                    UserName = email, NormalizedUserName = email.ToUpperInvariant(),
                    Email = email, NormalizedEmail = email.ToUpperInvariant(),
                    EmailConfirmed = true, SecurityStamp = Guid.NewGuid().ToString(),
                    FirstName = $"Student{i}", LastName = "Generated"
                };
                users.Add(user);

                var student = new Student
                {
                    UserId = user.Id,
                    StudentId = studentCode,
                    DateOfBirth = new DateTime(2000, 1, 1).AddDays(birthDay),
                    Address = "Generated address",
                    EnrollmentDate = new DateTime(2024, 9, 1),
                    DepartmentId = departments[i % departments.Count].Id
                };
                students.Add(student);

                for (var k = 0; k < coursesPerStudent; k++)
                {
                    var courseId = courseIds[(i * 7 + k * courseStep) % courseIds.Count];
                    enrollments.Add(new Enrollment
                    {
                        StudentId = student.Id,
                        CourseId = courseId,
                        SemesterId = semesters[k % semesters.Count].Id,
                        EnrollmentDate = new DateTime(2025, 1, 15),
                        Grade = grades[k].Graded ? grades[k].Grade : null
                    });
                }
            }

            if (students.Count == 0) continue;
            context.Users.AddRange(users);
            context.Students.AddRange(students);
            context.Enrollments.AddRange(enrollments);
            await context.SaveChangesAsync(ct);
            context.ChangeTracker.Clear();
        }
    }

    // A step that shares no factor with the course count visits every course once before repeating one.
    private static int CoprimeStep(int courseCount)
    {
        var step = PreferredCourseStep;
        while (GreatestCommonDivisor(step, Math.Max(courseCount, 1)) != 1)
        {
            step++;
        }
        return step;
    }

    private static int GreatestCommonDivisor(int a, int b) => b == 0 ? a : GreatestCommonDivisor(b, a % b);
}
