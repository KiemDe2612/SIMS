namespace SIMS.Persistence.Queries;

/// <summary>Builds SQL LIKE patterns from user text, escaping the wildcard characters so "50%" searches for "50%".</summary>
internal static class LikePattern
{
    public const string Escape = "\\";

    public static string Contains(string text) => "%" + Escaped(text) + "%";

    public static string StartsWith(string text) => Escaped(text) + "%";

    private static string Escaped(string text) =>
        text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");
}
