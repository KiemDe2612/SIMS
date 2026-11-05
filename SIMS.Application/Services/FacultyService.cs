using SIMS.Application.DTOs;
using SIMS.Application.Interfaces;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;

namespace SIMS.Application.Services;

public class FacultyService : IFacultyService
{
    private readonly IUnitOfWork _unitOfWork;

    public FacultyService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Faculty?> GetFacultyByUserIdAsync(string userId)
    {
        var faculties = await _unitOfWork.Repository<Faculty>().FindAsync(f => f.UserId == userId);
        return faculties.FirstOrDefault();
    }

    public async Task<bool> IsFacultyAssignedToCourseAsync(string userId, Guid courseId)
    {
        var faculty = await GetFacultyByUserIdAsync(userId);
        if (faculty == null) return false;

        var course = await GetCourseByIdAsync(courseId);
        return course != null && course.AssignedFacultyId == faculty.Id;
    }

    public async Task<IEnumerable<Course>> GetAssignedCoursesAsync(string userId)
    {
        var faculty = await GetFacultyByUserIdAsync(userId);
        
        if (faculty == null) return new List<Course>();

        var courses = await _unitOfWork.Repository<Course>().FindAsync(c => c.AssignedFacultyId == faculty.Id);
        return courses;
    }

    public async Task<Course?> GetCourseByIdAsync(Guid courseId)
    {
        return await _unitOfWork.Repository<Course>().GetByIdAsync(courseId);
    }

    public async Task<IEnumerable<CourseGradeDto>> GetCourseGradesAsync(Guid courseId)
    {
        var enrollments = (await _unitOfWork.Repository<Enrollment>().FindAsync(e => e.CourseId == courseId)).ToList();
        if (enrollments.Count == 0) return new List<CourseGradeDto>();

        var studentIds = enrollments.Select(e => e.StudentId).Distinct().ToList();
        var students = await _unitOfWork.Repository<Student>().FindAsync(s => studentIds.Contains(s.Id));
        var studentsById = students.ToDictionary(s => s.Id);

        var userIds = students.Select(s => s.UserId).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();
        var users = await _unitOfWork.Repository<AppUser>().FindAsync(u => userIds.Contains(u.Id));
        var usersById = users.ToDictionary(u => u.Id);

        var result = new List<CourseGradeDto>();
        foreach (var enrollment in enrollments)
        {
            if (studentsById.TryGetValue(enrollment.StudentId, out var student))
            {
                usersById.TryGetValue(student.UserId, out var appUser);
                var fullName = appUser != null ? $"{appUser.FirstName} {appUser.LastName}".Trim() : "";
                if (string.IsNullOrWhiteSpace(fullName)) fullName = student.StudentId;

                result.Add(new CourseGradeDto
                {
                    EnrollmentId = enrollment.Id,
                    StudentId = student.Id,
                    StudentCode = student.StudentId,
                    StudentName = fullName,
                    Grade = enrollment.Grade
                });
            }
        }

        return result;
    }

    public async Task<bool> UpdateGradesAsync(Guid courseId, IEnumerable<CourseGradeUpdateDto> updates)
    {
        var updateList = updates?.ToList() ?? new List<CourseGradeUpdateDto>();
        if (updateList.Count == 0) return true;

        foreach (var update in updateList)
        {
            if (update.Grade.HasValue && (update.Grade.Value < 0.0 || update.Grade.Value > 10.0))
            {
                throw new ArgumentOutOfRangeException(nameof(updates), "Điểm phải nằm trong khoảng từ 0 đến 10 hoặc để trống.");
            }
        }

        var enrollmentsToUpdate = new List<Enrollment>();
        foreach (var update in updateList)
        {
            var enrollment = await _unitOfWork.Repository<Enrollment>().GetByIdAsync(update.EnrollmentId);
            if (enrollment == null || enrollment.CourseId != courseId)
            {
                return false;
            }
            enrollment.Grade = update.Grade;
            enrollmentsToUpdate.Add(enrollment);
        }

        foreach (var enrollment in enrollmentsToUpdate)
        {
            _unitOfWork.Repository<Enrollment>().Update(enrollment);
        }

        await _unitOfWork.CompleteAsync();
        return true;
    }
}
