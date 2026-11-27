using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIMS.Application.Interfaces;
using SIMS.Domain.Constants;
using SIMS.Infrastructure.Exporters;
using SIMS.Web.Models;

namespace SIMS.Web.Controllers;

/// <summary>Grade statistics. Faculty see only their own courses; semester-wide rankings are for administrators.</summary>
[Authorize(Roles = $"{AppRoles.Faculty},{AppRoles.Administrator}")]
public class ReportsController : Controller
{
    private const int MaxTopStudents = 100;

    private readonly IAcademicStatisticsService _statistics;
    private readonly IFacultyService _facultyService;
    private readonly ICourseService _courseService;
    private readonly IEnumerable<IGpaCalculationStrategy> _strategies;

    public ReportsController(
        IAcademicStatisticsService statistics,
        IFacultyService facultyService,
        ICourseService courseService,
        IEnumerable<IGpaCalculationStrategy> strategies)
    {
        _statistics = statistics;
        _facultyService = facultyService;
        _courseService = courseService;
        _strategies = strategies;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    public async Task<IActionResult> Index()
    {
        IEnumerable<ReportCourseItem> courses;
        if (User.IsInRole(AppRoles.Administrator))
        {
            courses = (await _courseService.GetAllCoursesAsync()).Select(c => new ReportCourseItem(c.Id, c.Code, c.Title));
        }
        else
        {
            courses = (await _facultyService.GetAssignedCoursesAsync(UserId)).Select(c => new ReportCourseItem(c.Id, c.Code, c.Title));
        }
        return View(courses.OrderBy(c => c.Code).ToList());
    }

    public async Task<IActionResult> Course(Guid id, Guid? semesterId)
    {
        if (!await _facultyService.CanManageCourseAsync(UserId, User.IsInRole(AppRoles.Administrator), id)) return Forbid();

        var statistics = await _statistics.GetCourseStatisticsAsync(id, semesterId);
        if (statistics == null) return NotFound();

        return View(new CourseReportViewModel(statistics, await _statistics.GetSemestersAsync(), semesterId));
    }

    [HttpGet]
    public async Task<IActionResult> ExportCourse(Guid id, Guid? semesterId)
    {
        if (!await _facultyService.CanManageCourseAsync(UserId, User.IsInRole(AppRoles.Administrator), id)) return Forbid();

        var statistics = await _statistics.GetCourseStatisticsAsync(id, semesterId);
        if (statistics == null) return NotFound();

        var summary = statistics.Summary;
        var lines = new List<string>
        {
            CsvExporter.FormatRow(new object?[] { "Course", "Title", "Enrolled", "Graded", "Average", "Median", "Min", "Max", "PassRate" }),
            CsvExporter.FormatRow(new object?[]
            {
                statistics.CourseCode, statistics.CourseTitle, summary.EnrolledCount, summary.GradedCount,
                Format(summary.Average), Format(summary.Median), Format(summary.Min), Format(summary.Max), Format(summary.PassRate)
            }),
            string.Empty,
            CsvExporter.FormatRow(new object?[] { "Range", "Count" })
        };
        lines.AddRange(summary.Distribution.Select(b => CsvExporter.FormatRow(new object?[] { b.Label, b.Count })));

        var bytes = new UTF8Encoding(true).GetPreamble().Concat(Encoding.UTF8.GetBytes(string.Join("\r\n", lines) + "\r\n")).ToArray();
        return File(bytes, "text/csv", $"statistics-{statistics.CourseCode}.csv");
    }

    [Authorize(Roles = AppRoles.Administrator)]
    public async Task<IActionResult> Semester(Guid? semesterId, string? scale, int top = 10)
    {
        var semesters = await _statistics.GetSemestersAsync();
        var selected = semesterId ?? semesters.FirstOrDefault(s => s.IsActive)?.Id ?? semesters.FirstOrDefault()?.Id;
        var strategy = _strategies.FirstOrDefault(s => s.GetType().Name == scale)
                       ?? _strategies.First(s => s.GetType().Name == "TenPointStrategy");
        top = Math.Clamp(top, 1, MaxTopStudents);

        SIMS.Application.DTOs.SemesterStatistics? statistics = null;
        if (selected.HasValue)
        {
            statistics = await _statistics.GetSemesterStatisticsAsync(selected.Value, strategy, top);
        }

        var scales = _strategies.Select(s => new ScaleOption(s.GetType().Name, s.ScaleName)).ToList();
        return View(new SemesterReportViewModel(statistics, semesters, selected, scales, strategy.GetType().Name, top));
    }

    private static string Format(double? value) => value?.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty;
}
