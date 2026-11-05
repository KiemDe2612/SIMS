namespace SIMS.Domain.Constants;

public static class AppConstants
{
    /// <summary>Email domain (with leading @) appended to a student ID to form the default account email.</summary>
    public const string DefaultEmailDomain = "@sims.com";

    /// <summary>Suffix appended to a student ID to form the default initial password.</summary>
    public const string DefaultPasswordSuffix = "@123";

    /// <summary>Minimum passing grade required to satisfy course prerequisites.</summary>
    public const double MinimumPassingGrade = 5.0;
}
