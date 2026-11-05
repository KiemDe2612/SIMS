using SIMS.Application.DTOs;
using SIMS.Domain.Entities;

namespace SIMS.Application.Interfaces;

public interface IFacultyService
{
    Task<IEnumerable<Course>> GetAssignedCoursesAsync(string userId);
    Task<Course?> GetCourseByIdAsync(Guid courseId);
    Task<Faculty?> GetFacultyByUserIdAsync(string userId);
    Task<bool> IsFacultyAssignedToCourseAsync(string userId, Guid courseId);
    Task<IEnumerable<CourseGradeDto>> GetCourseGradesAsync(Guid courseId);
    Task<bool> UpdateGradesAsync(Guid courseId, IEnumerable<CourseGradeUpdateDto> updates);
}
