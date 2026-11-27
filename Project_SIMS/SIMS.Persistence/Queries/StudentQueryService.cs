using Microsoft.EntityFrameworkCore;
using SIMS.Application.DTOs;
using SIMS.Application.Interfaces;
using SIMS.Persistence.Data;

namespace SIMS.Persistence.Queries;

/// <summary>
/// Student list query: one COUNT and one page query, read-only (AsNoTracking), with account name and e-mail joined in the database.
/// This replaces loading every student and then asking for each account separately.
/// </summary>
public class StudentQueryService : IStudentQueryService
{
    private readonly ApplicationDbContext _context;

    public StudentQueryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<StudentDto>> GetPageAsync(StudentListQuery query, CancellationToken cancellationToken = default)
    {
        var request = new PageRequest(query.Page, query.PageSize);
        var students = _context.Students.AsNoTracking().AsQueryable();

        if (query.DepartmentId.HasValue)
        {
            students = students.Where(s => s.DepartmentId == query.DepartmentId.Value);
        }

        var search = query.Search?.Trim();
        if (!string.IsNullOrEmpty(search))
        {
            var contains = LikePattern.Contains(search);
            var startsWith = LikePattern.StartsWith(search);
            students = students.Where(s =>
                EF.Functions.Like(s.StudentId, contains, LikePattern.Escape)
                || (s.User != null && (EF.Functions.Like(s.User.FirstName, contains, LikePattern.Escape)
                                       || EF.Functions.Like(s.User.LastName, contains, LikePattern.Escape)
                                       || EF.Functions.Like(s.User.Email!, startsWith, LikePattern.Escape))));
        }

        var total = await students.CountAsync(cancellationToken);

        var ordered = (query.Sort?.ToLowerInvariant()) switch
        {
            ListSort.IdDesc => students.OrderByDescending(s => s.StudentId),
            ListSort.Name => students.OrderBy(s => s.User!.FirstName).ThenBy(s => s.User!.LastName).ThenBy(s => s.StudentId),
            ListSort.NameDesc => students.OrderByDescending(s => s.User!.FirstName).ThenByDescending(s => s.User!.LastName).ThenBy(s => s.StudentId),
            ListSort.DateOfBirth => students.OrderBy(s => s.DateOfBirth).ThenBy(s => s.StudentId),
            ListSort.DateOfBirthDesc => students.OrderByDescending(s => s.DateOfBirth).ThenBy(s => s.StudentId),
            _ => students.OrderBy(s => s.StudentId)
        };

        var items = await ordered
            .Skip(request.Skip)
            .Take(request.PageSize)
            .Select(s => new StudentDto
            {
                Id = s.Id,
                StudentId = s.StudentId,
                FirstName = s.User != null ? s.User.FirstName : string.Empty,
                LastName = s.User != null ? s.User.LastName : string.Empty,
                Email = s.User != null ? s.User.Email ?? string.Empty : string.Empty,
                DateOfBirth = s.DateOfBirth,
                Address = s.Address,
                DepartmentId = s.DepartmentId,
                DepartmentName = s.Department != null ? s.Department.Name : "N/A"
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<StudentDto>(items, request.Page, request.PageSize, total);
    }
}
