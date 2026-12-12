using System.Text;

namespace SIMS.Application.Services.Import;

/// <summary>
/// Records of a CSV text. <paramref name="UnterminatedQuoteLine"/> is the line of a quote that is never closed;
/// the record containing it is left out of <paramref name="Records"/> because its content cannot be trusted.
/// </summary>
public record CsvDocument(IReadOnlyList<(int LineNumber, string[] Fields)> Records, int? UnterminatedQuoteLine);

/// <summary>
/// Minimal RFC 4180 CSV reader: quoted fields, doubled quotes, commas and line breaks inside quotes,
/// CR / LF / CRLF line endings and a UTF-8 BOM. Upload size is capped by the caller (see ImportConstants.MaxUploadBytes).
/// </summary>
public static class CsvParser
{
    /// <summary>Reads the whole stream and returns every non-empty record with the 1-based line where it starts.</summary>
    public static async Task<IReadOnlyList<(int LineNumber, string[] Fields)>> ReadRecordsAsync(Stream stream, CancellationToken cancellationToken = default)
        => Parse(await ReadTextAsync(stream, cancellationToken));

    /// <summary>Like <see cref="ReadRecordsAsync"/>, but also detects a quoted field that is never closed.</summary>
    public static async Task<CsvDocument> ReadDocumentAsync(Stream stream, CancellationToken cancellationToken = default)
        => ParseDocument(await ReadTextAsync(stream, cancellationToken));

    /// <summary>Splits the text into non-empty records. An unclosed quote takes the rest of the text into its field.</summary>
    public static IReadOnlyList<(int LineNumber, string[] Fields)> Parse(string text) => Scan(text).Records;

    /// <summary>Like <see cref="Parse"/>, but drops the record with an unclosed quote and reports where it was opened.</summary>
    public static CsvDocument ParseDocument(string text)
    {
        var (records, openQuoteLine) = Scan(text);
        if (openQuoteLine.HasValue)
        {
            records.RemoveAt(records.Count - 1);
        }
        return new CsvDocument(records, openQuoteLine);
    }

    private static async Task<string> ReadTextAsync(Stream stream, CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(stream, new UTF8Encoding(false), detectEncodingFromByteOrderMarks: true, leaveOpen: true);
        return await reader.ReadToEndAsync(cancellationToken);
    }

    private static (List<(int LineNumber, string[] Fields)> Records, int? OpenQuoteLine) Scan(string text)
    {
        var records = new List<(int LineNumber, string[] Fields)>();
        var fields = new List<string>();
        var current = new StringBuilder();
        var inQuotes = false;
        var recordHasContent = false;
        var line = 1;
        var recordStartLine = 1;
        var quoteStartLine = 1;

        void EndRecord()
        {
            if (recordHasContent || current.Length > 0)
            {
                fields.Add(current.ToString());
                records.Add((recordStartLine, fields.ToArray()));
            }
            fields.Clear();
            current.Clear();
            recordHasContent = false;
        }

        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];

            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"') { current.Append('"'); i++; }
                    else { inQuotes = false; }
                }
                else
                {
                    if (c == '\n') line++;
                    current.Append(c);
                }
                continue;
            }

            switch (c)
            {
                case '"' when current.Length == 0:
                    inQuotes = true;
                    quoteStartLine = line;
                    recordHasContent = true;
                    break;
                case ',':
                    fields.Add(current.ToString());
                    current.Clear();
                    recordHasContent = true;
                    break;
                case '\r':
                case '\n':
                    if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n') i++;
                    EndRecord();
                    line++;
                    recordStartLine = line;
                    break;
                default:
                    current.Append(c);
                    recordHasContent = true;
                    break;
            }
        }

        EndRecord();
        return (records, inQuotes ? quoteStartLine : null);
    }
}
