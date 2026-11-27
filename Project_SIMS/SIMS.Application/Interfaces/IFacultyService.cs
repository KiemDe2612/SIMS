using SIMS.Application.DTOs;
using SIMS.Domain.Entities;

namespace SIMS.Application.Interfaces;

public interface IFacultyService
{
    Task<IEnumerable<Course>> GetAssignedCoursesAsync(string userId);
    Task<Course?> GetCourseByIdAsync(Guid courseId);
    Task<IEnumerable<CourseGradeDto>> GetCourseGradesAsync(Guid courseId);
    Task UpdateGradesAsync(IEnumerable<CourseGradeUpdateDto> updates);

    /// <summary>True for administrators, or when the course is assigned to the faculty member with this account id.</summary>
    Task<bool> CanManageCourseAsync(string userId, bool isAdministrator, Guid courseId);
}
