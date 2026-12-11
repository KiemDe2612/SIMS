namespace SIMS.Domain.Constants;

public static class AppRoles
{
    public const string Administrator = "Administrator";
    public const string Faculty = "Faculty";
    public const string Student = "Student";
}

public static class AppConstants
{
    public const string DefaultEmailDomain = "@sims.com";
    public const string DefaultPasswordSuffix = "@Sims123";
    public const int MaxCreditsPerSemester = 24; // Giới hạn tín chỉ tối đa mỗi học kỳ
    public const double MinimumPassingGrade = 5.0; // Điểm đạt (thang 10)
    public const double MaxGrade = 10.0;
}


/// <summary>Limits and tuning values for importing and processing large data sets.</summary>
public static class ImportConstants
{
    public const int BatchSize = 1000;
    public const int MaxUploadBytes = 10 * 1024 * 1024;
    public const int MinStudentAgeYears = 15;
    public const int MaxStudentAgeYears = 80;
    public const string DateFormat = "yyyy-MM-dd";
}
