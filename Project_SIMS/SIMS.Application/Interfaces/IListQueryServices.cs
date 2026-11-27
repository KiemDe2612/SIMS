using SIMS.Application.DTOs;

namespace SIMS.Application.Interfaces;

/// <summary>Search, department filter, sort and page requested for the student list.</summary>
public record StudentListQuery(string? Search = null, Guid? DepartmentId = null, string? Sort = null, int Page = 1, int PageSize = PageRequest.DefaultPageSize);

/// <summary>Search, department filter, sort and page requested for the course list.</summary>
public record CourseListQuery(string? Search = null, Guid? DepartmentId = null, string? Sort = null, int Page = 1, int PageSize = PageRequest.DefaultPageSize);

/// <summary>Sort keys accepted by the list queries. Anything else falls back to the default order.</summary>
public static class ListSort
{
    public const string Id = "id";
    public const string IdDesc = "id_desc";
    public const string Name = "name";
    public const string NameDesc = "name_desc";
    public const string DateOfBirth = "dob";
    public const string DateOfBirthDesc = "dob_desc";
    public const string Code = "code";
    public const string CodeDesc = "code_desc";
    public const string Title = "title";
    public const string TitleDesc = "title_desc";
    public const string Credits = "credits";
    public const string CreditsDesc = "credits_desc";
}

/// <summary>Reads one page of students. Filtering, sorting and paging run in the database, never in memory.</summary>
public interface IStudentQueryService
{
    Task<PagedResult<StudentDto>> GetPageAsync(StudentListQuery query, CancellationToken cancellationToken = default);
}

/// <summary>Reads one page of courses. Filtering, sorting and paging run in the database, never in memory.</summary>
public interface ICourseQueryService
{
    Task<PagedResult<CourseDto>> GetPageAsync(CourseListQuery query, CancellationToken cancellationToken = default);
}
