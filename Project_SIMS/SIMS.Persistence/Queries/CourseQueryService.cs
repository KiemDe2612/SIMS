using Microsoft.EntityFrameworkCore;
using SIMS.Application.DTOs;
using SIMS.Application.Interfaces;
using SIMS.Persistence.Data;

namespace SIMS.Persistence.Queries;

/// <summary>Course list query: filtering, sorting and paging in the database (one COUNT and one page query).</summary>
public class CourseQueryService : ICourseQueryService
{
    private readonly ApplicationDbContext _context;

    public CourseQueryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<CourseDto>> GetPageAsync(CourseListQuery query, CancellationToken cancellationToken = default)
    {
        var request = new PageRequest(query.Page, query.PageSize);
        var courses = _context.Courses.AsNoTracking().AsQueryable();

        if (query.DepartmentId.HasValue)
        {
            courses = courses.Where(c => c.DepartmentId == query.DepartmentId.Value);
        }

        var search = query.Search?.Trim();
        if (!string.IsNullOrEmpty(search))
        {
            var contains = LikePattern.Contains(search);
            courses = courses.Where(c => EF.Functions.Like(c.Code, contains, LikePattern.Escape)
                                         || EF.Functions.Like(c.Title, contains, LikePattern.Escape));
        }

        var total = await courses.CountAsync(cancellationToken);

        var ordered = (query.Sort?.ToLowerInvariant()) switch
        {
            ListSort.CodeDesc => courses.OrderByDescending(c => c.Code),
            ListSort.Title => courses.OrderBy(c => c.Title).ThenBy(c => c.Code),
            ListSort.TitleDesc => courses.OrderByDescending(c => c.Title).ThenBy(c => c.Code),
            ListSort.Credits => courses.OrderBy(c => c.Credits).ThenBy(c => c.Code),
            ListSort.CreditsDesc => courses.OrderByDescending(c => c.Credits).ThenBy(c => c.Code),
            _ => courses.OrderBy(c => c.Code)
        };

        var items = await ordered
            .Skip(request.Skip)
            .Take(request.PageSize)
            .Select(c => new CourseDto
            {
                Id = c.Id,
                Code = c.Code,
                Title = c.Title,
                Credits = c.Credits,
                DepartmentName = c.Department != null ? c.Department.Name : "N/A",
                AssignedFacultyName = c.AssignedFacultyId != null ? "Assigned" : "Unassigned"
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<CourseDto>(items, request.Page, request.PageSize, total);
    }
}
