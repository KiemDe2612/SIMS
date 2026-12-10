using SIMS.Application.DTOs;
using SIMS.Application.Interfaces;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;

namespace SIMS.Application.Services.Queries;

/// <summary>
/// Student list query that goes through <see cref="IUnitOfWork"/> instead of the EF DbContext, so it works with any
/// storage (used when Storage:Provider is "Csv"). Same filters, search fields and sort keys as the SQL version, but
/// filtering, sorting and paging run in memory, so it is meant for file-backed storage, not for very large SQL tables.
/// </summary>
public class RepositoryStudentQueryService : IStudentQueryService
{
    private readonly IUnitOfWork _unitOfWork;

    public RepositoryStudentQueryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<StudentDto>> GetPageAsync(StudentListQuery query, CancellationToken cancellationToken = default)
    {
        var request = new PageRequest(query.Page, query.PageSize);

        var students = (await _unitOfWork.Repository<Student>().GetAllAsync()).AsEnumerable();
        if (query.DepartmentId.HasValue)
            students = students.Where(s => s.DepartmentId == query.DepartmentId.Value);

        var users = (await _unitOfWork.Repository<AppUser>().GetAllAsync()).ToDictionary(u => u.Id);
        var departments = (await _unitOfWork.Repository<Department>().GetAllAsync()).ToDictionary(d => d.Id, d => d.Name);

        AppUser? UserOf(Student s) => users.TryGetValue(s.UserId ?? string.Empty, out var u) ? u : null;

        var search = query.Search?.Trim();
        if (!string.IsNullOrEmpty(search))
        {
            students = students.Where(s =>
            {
                var user = UserOf(s);
                return Contains(s.StudentId, search)
                    || (user != null && (Contains(user.FirstName, search)
                                         || Contains(user.LastName, search)
                                         || (user.Email ?? string.Empty).StartsWith(search, StringComparison.OrdinalIgnoreCase)));
            });
        }

        var matching = students.ToList();

        string First(Student s) => UserOf(s)?.FirstName ?? string.Empty;
        string Last(Student s) => UserOf(s)?.LastName ?? string.Empty;

        var ordered = (query.Sort?.ToLowerInvariant()) switch
        {
            ListSort.IdDesc => matching.OrderByDescending(s => s.StudentId, StringComparer.OrdinalIgnoreCase),
            ListSort.Name => matching.OrderBy(First, StringComparer.OrdinalIgnoreCase).ThenBy(Last, StringComparer.OrdinalIgnoreCase).ThenBy(s => s.StudentId, StringComparer.OrdinalIgnoreCase),
            ListSort.NameDesc => matching.OrderByDescending(First, StringComparer.OrdinalIgnoreCase).ThenByDescending(Last, StringComparer.OrdinalIgnoreCase).ThenBy(s => s.StudentId, StringComparer.OrdinalIgnoreCase),
            ListSort.DateOfBirth => matching.OrderBy(s => s.DateOfBirth).ThenBy(s => s.StudentId, StringComparer.OrdinalIgnoreCase),
            ListSort.DateOfBirthDesc => matching.OrderByDescending(s => s.DateOfBirth).ThenBy(s => s.StudentId, StringComparer.OrdinalIgnoreCase),
            _ => matching.OrderBy(s => s.StudentId, StringComparer.OrdinalIgnoreCase)
        };

        var items = ordered
            .Skip(request.Skip)
            .Take(request.PageSize)
            .Select(s =>
            {
                var user = UserOf(s);
                return new StudentDto
                {
                    Id = s.Id,
                    StudentId = s.StudentId,
                    FirstName = user?.FirstName ?? string.Empty,
                    LastName = user?.LastName ?? string.Empty,
                    Email = user?.Email ?? string.Empty,
                    DateOfBirth = s.DateOfBirth,
                    Address = s.Address,
                    DepartmentId = s.DepartmentId,
                    DepartmentName = departments.TryGetValue(s.DepartmentId, out var name) ? name : "N/A"
                };
            })
            .ToList();

        return new PagedResult<StudentDto>(items, request.Page, request.PageSize, matching.Count);
    }

    private static bool Contains(string? text, string search) =>
        text != null && text.Contains(search, StringComparison.OrdinalIgnoreCase);
}

/// <summary>Course list query that goes through <see cref="IUnitOfWork"/> (see <see cref="RepositoryStudentQueryService"/>).</summary>
public class RepositoryCourseQueryService : ICourseQueryService
{
    private readonly IUnitOfWork _unitOfWork;

    public RepositoryCourseQueryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<CourseDto>> GetPageAsync(CourseListQuery query, CancellationToken cancellationToken = default)
    {
        var request = new PageRequest(query.Page, query.PageSize);

        var courses = (await _unitOfWork.Repository<Course>().GetAllAsync()).AsEnumerable();
        if (query.DepartmentId.HasValue)
            courses = courses.Where(c => c.DepartmentId == query.DepartmentId.Value);

        var search = query.Search?.Trim();
        if (!string.IsNullOrEmpty(search))
        {
            courses = courses.Where(c => (c.Code ?? string.Empty).Contains(search, StringComparison.OrdinalIgnoreCase)
                                         || (c.Title ?? string.Empty).Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var matching = courses.ToList();
        var departments = (await _unitOfWork.Repository<Department>().GetAllAsync()).ToDictionary(d => d.Id, d => d.Name);

        var ordered = (query.Sort?.ToLowerInvariant()) switch
        {
            ListSort.CodeDesc => matching.OrderByDescending(c => c.Code, StringComparer.OrdinalIgnoreCase),
            ListSort.Title => matching.OrderBy(c => c.Title, StringComparer.OrdinalIgnoreCase).ThenBy(c => c.Code, StringComparer.OrdinalIgnoreCase),
            ListSort.TitleDesc => matching.OrderByDescending(c => c.Title, StringComparer.OrdinalIgnoreCase).ThenBy(c => c.Code, StringComparer.OrdinalIgnoreCase),
            ListSort.Credits => matching.OrderBy(c => c.Credits).ThenBy(c => c.Code, StringComparer.OrdinalIgnoreCase),
            ListSort.CreditsDesc => matching.OrderByDescending(c => c.Credits).ThenBy(c => c.Code, StringComparer.OrdinalIgnoreCase),
            _ => matching.OrderBy(c => c.Code, StringComparer.OrdinalIgnoreCase)
        };

        var items = ordered
            .Skip(request.Skip)
            .Take(request.PageSize)
            .Select(c => new CourseDto
            {
                Id = c.Id,
                Code = c.Code,
                Title = c.Title,
                Credits = c.Credits,
                DepartmentName = departments.TryGetValue(c.DepartmentId, out var name) ? name : "N/A",
                AssignedFacultyName = c.AssignedFacultyId != null ? "Assigned" : "Unassigned"
            })
            .ToList();

        return new PagedResult<CourseDto>(items, request.Page, request.PageSize, matching.Count);
    }
}
