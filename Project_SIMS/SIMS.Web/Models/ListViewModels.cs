using SIMS.Application.DTOs;
using SIMS.Application.Interfaces;
using SIMS.Domain.Entities;

namespace SIMS.Web.Models;

/// <summary>Everything the student list page needs: the page of rows, the current filters and the department choices.</summary>
public record StudentListViewModel(PagedResult<StudentDto> Result, StudentListQuery Query, IReadOnlyList<Department> Departments);

/// <summary>Everything the course list page needs: the page of rows, the current filters and the department choices.</summary>
public record CourseListViewModel(PagedResult<CourseDto> Result, CourseListQuery Query, IReadOnlyList<Department> Departments);
