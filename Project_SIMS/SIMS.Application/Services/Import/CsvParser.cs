using System.Text;

namespace SIMS.Application.Services.Import;

/// <summary>
/// Minimal RFC 4180 CSV reader: quoted fields, doubled quotes, commas and line breaks inside quotes,
/// CR / LF / CRLF line endings and a UTF-8 BOM. Upload size is capped by the caller (see ImportConstants.MaxUploadBytes).
/// </summary>
public static class CsvParser
{
    /// <summary>Reads the whole stream and returns every non-empty record with the 1-based line where it starts.</summary>
    public static async Task<IReadOnlyList<(int LineNumber, string[] Fields)>> ReadRecordsAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        using var reader = new StreamReader(stream, new UTF8Encoding(false), detectEncodingFromByteOrderMarks: true, leaveOpen: true);
        var text = await reader.ReadToEndAsync(cancellationToken);
        return Parse(text);
    }

    public static IReadOnlyList<(int LineNumber, string[] Fields)> Parse(string text)
    {
        var records = new List<(int, string[])>();
        var fields = new List<string>();
        var current = new StringBuilder();
        var inQuotes = false;
        var recordHasContent = false;
        var line = 1;
        var recordStartLine = 1;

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
        return records;
    }
}
