using SIMS.Application.DTOs;

namespace SIMS.Web.Models;

public record ReportCourseItem(Guid Id, string Code, string Title);

public record CourseReportViewModel(CourseStatistics Statistics, IReadOnlyList<SemesterOption> Semesters, Guid? SelectedSemesterId);

public record ScaleOption(string Key, string Name);

public record SemesterReportViewModel(
    SemesterStatistics? Statistics,
    IReadOnlyList<SemesterOption> Semesters,
    Guid? SelectedSemesterId,
    IReadOnlyList<ScaleOption> Scales,
    string SelectedScale,
    int TopN);
