using SIMS.Application.DTOs;
using SIMS.Application.Interfaces;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;

namespace SIMS.Application.Services.Grading;

/// <summary>
/// Class and semester statistics. Data is read once (enrollments of the semester, then courses and students into dictionaries),
/// grouped in a single pass, and only the top N students are looked up for their display names.
/// Overall cost: O(E + S log S) for E enrollments and S students.
/// </summary>
public class AcademicStatisticsService : IAcademicStatisticsService
{
    private readonly IUnitOfWork _unitOfWork;

    public AcademicStatisticsService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<SemesterOption>> GetSemestersAsync()
    {
        var semesters = await _unitOfWork.Repository<Semester>().GetAllAsync();
        return semesters.OrderByDescending(s => s.StartDate).Select(s => new SemesterOption(s.Id, s.Name, s.IsActive)).ToList();
    }

    public async Task<CourseStatistics?> GetCourseStatisticsAsync(Guid courseId, Guid? semesterId = null)
    {
        var course = await _unitOfWork.Repository<Course>().GetByIdAsync(courseId);
        if (course == null) return null;

        var enrollments = semesterId.HasValue
            ? await _unitOfWork.Repository<Enrollment>().FindAsync(e => e.CourseId == courseId && e.SemesterId == semesterId.Value)
            : await _unitOfWork.Repository<Enrollment>().FindAsync(e => e.CourseId == courseId);

        var summary = GradeSummaryCalculator.Calculate(enrollments.Select(e => e.Grade));
        return new CourseStatistics(course.Id, course.Code, course.Title, semesterId, summary);
    }

    public async Task<SemesterStatistics?> GetSemesterStatisticsAsync(Guid semesterId, IGpaCalculationStrategy strategy, int topN = 10)
    {
        var semester = await _unitOfWork.Repository<Semester>().GetByIdAsync(semesterId);
        if (semester == null) return null;

        var enrollments = (await _unitOfWork.Repository<Enrollment>().FindAsync(e => e.SemesterId == semesterId)).ToList();
        var summary = GradeSummaryCalculator.Calculate(enrollments.Select(e => e.Grade));

        var coursesById = (await _unitOfWork.Repository<Course>().GetAllAsync()).ToDictionary(c => c.Id);
        var studentsById = (await _unitOfWork.Repository<Student>().GetAllAsync()).ToDictionary(s => s.Id);

        // One grade list per student, built in a single pass over the enrollments.
        var gradesByStudent = new Dictionary<Guid, List<GradeItem>>();
        foreach (var enrollment in enrollments)
        {
            if (!enrollment.Grade.HasValue || !coursesById.TryGetValue(enrollment.CourseId, out var course)) continue;

            if (!gradesByStudent.TryGetValue(enrollment.StudentId, out var items))
            {
                items = new List<GradeItem>();
                gradesByStudent[enrollment.StudentId] = items;
            }
            items.Add(new GradeItem(course.Code, course.Title, course.Credits, semesterId, enrollment.Grade));
        }

        var ranked = gradesByStudent
            .Where(pair => studentsById.ContainsKey(pair.Key))
            .Select(pair => (Student: studentsById[pair.Key], Gpa: strategy.CalculateGpa(pair.Value), Credits: pair.Value.Where(g => g.Grade >= Domain.Constants.AppConstants.MinimumPassingGrade).Sum(g => g.Credits)))
            .OrderByDescending(x => x.Gpa)
            .ThenBy(x => x.Student.StudentId, StringComparer.Ordinal)
            .Take(Math.Max(0, topN))
            .ToList();

        var names = await LoadNamesAsync(ranked.Select(x => x.Student.UserId));

        var top = new List<RankedStudent>(ranked.Count);
        for (var i = 0; i < ranked.Count; i++)
        {
            // Competition ranking: equal GPA => equal rank, the next different GPA skips the shared positions.
            var rank = i > 0 && ranked[i].Gpa == ranked[i - 1].Gpa ? top[i - 1].Rank : i + 1;
            var (student, gpa, credits) = ranked[i];
            top.Add(new RankedStudent(rank, student.StudentId, names.GetValueOrDefault(student.UserId, string.Empty), gpa, credits));
        }

        return new SemesterStatistics(semester.Id, semester.Name, strategy.ScaleName, summary, top);
    }

    private async Task<Dictionary<string, string>> LoadNamesAsync(IEnumerable<string> userIds)
    {
        var ids = userIds.Where(id => !string.IsNullOrEmpty(id)).ToHashSet();
        if (ids.Count == 0) return new Dictionary<string, string>();

        var users = await _unitOfWork.Repository<AppUser>().FindAsync(u => ids.Contains(u.Id));
        return users.ToDictionary(u => u.Id, u => $"{u.FirstName} {u.LastName}".Trim());
    }
}
