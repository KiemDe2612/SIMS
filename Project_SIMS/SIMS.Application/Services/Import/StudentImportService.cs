using System.Globalization;
using System.Text.RegularExpressions;
using SIMS.Application.DTOs;
using SIMS.Application.Interfaces;
using SIMS.Domain.Constants;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;

namespace SIMS.Application.Services.Import;

/// <summary>
/// Imports students from CSV. Existing student ids, e-mails and departments are loaded once into hash lookups
/// (no query per row) and valid rows are written in batches of <see cref="ImportConstants.BatchSize"/>.
/// Imported students get an account without a password, so they cannot sign in until an administrator sets one;
/// hashing thousands of passwords during an import would take minutes.
/// </summary>
public class StudentImportService : IStudentImportService
{
    private static readonly string[] RequiredColumns =
        { "StudentId", "FirstName", "LastName", "Email", "DateOfBirth", "Address", "DepartmentCode" };

    private static readonly Regex StudentIdPattern = new(@"^[A-Za-z]{2,3}\d{4,6}$", RegexOptions.Compiled);
    private static readonly Regex EmailPattern = new(@"^[^@\s,;]+@[^@\s,;]+\.[^@\s,;]+$", RegexOptions.Compiled);

    private readonly IUnitOfWork _unitOfWork;

    public StudentImportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ImportResult> ImportAsync(Stream csv, CancellationToken cancellationToken = default)
    {
        var document = await CsvParser.ReadDocumentAsync(csv, cancellationToken);
        var records = document.Records;
        var errors = new List<ImportError>();

        if (records.Count == 0)
        {
            var problem = document.UnterminatedQuoteLine is { } quoteLine
                ? UnterminatedQuote(quoteLine)
                : new ImportError(1, "The file is empty.");
            return new ImportResult(0, 0, 0, new[] { problem });
        }

        var columnIndex = MapHeader(records[0].Fields, errors);
        if (columnIndex == null)
        {
            return new ImportResult(0, 0, 0, errors);
        }

        var departmentsByCode = (await _unitOfWork.Repository<Department>().GetAllAsync())
            .ToDictionary(d => d.Code, d => d.Id, StringComparer.OrdinalIgnoreCase);
        var knownStudentIds = (await _unitOfWork.Repository<Student>().GetAllAsync())
            .Select(s => s.StudentId).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var knownEmails = (await _unitOfWork.Repository<AppUser>().GetAllAsync())
            .Select(u => u.Email ?? string.Empty).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var seenInFile = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seenEmailsInFile = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var batchUsers = new List<AppUser>(ImportConstants.BatchSize);
        var batchStudents = new List<Student>(ImportConstants.BatchSize);
        var imported = 0;
        var dataRows = records.Count - 1;

        async Task FlushAsync()
        {
            if (batchStudents.Count == 0) return;
            await _unitOfWork.Repository<AppUser>().AddRangeAsync(batchUsers);
            await _unitOfWork.Repository<Student>().AddRangeAsync(batchStudents);
            await _unitOfWork.CompleteAsync();
            imported += batchStudents.Count;
            batchUsers.Clear();
            batchStudents.Clear();
        }

        for (var i = 1; i < records.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (lineNumber, fields) = records[i];
            var columnCount = records[0].Fields.Length;
            // Extra values mean an unquoted comma moved data into the wrong column; empty ones (spreadsheet exports) are harmless.
            if (fields.Skip(columnCount).Any(value => !string.IsNullOrWhiteSpace(value)))
            {
                errors.Add(new ImportError(lineNumber,
                    $"The row has {fields.Length} values but the header has {columnCount} columns. Put values that contain a comma in double quotes."));
                continue;
            }

            var row = ToRow(lineNumber, fields, columnIndex);
            var rowErrors = Validate(row, departmentsByCode, knownStudentIds, knownEmails, seenInFile, seenEmailsInFile, out var departmentId, out var dateOfBirth);

            if (rowErrors.Count > 0)
            {
                errors.AddRange(rowErrors.Select(message => new ImportError(lineNumber, message)));
                continue;
            }

            seenInFile.Add(row.StudentId);
            seenEmailsInFile.Add(row.Email);

            var user = new AppUser
            {
                UserName = row.Email,
                NormalizedUserName = row.Email.ToUpperInvariant(),
                Email = row.Email,
                NormalizedEmail = row.Email.ToUpperInvariant(),
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString(),
                FirstName = Neutralize(row.FirstName),
                LastName = Neutralize(row.LastName)
            };
            batchUsers.Add(user);
            batchStudents.Add(new Student
            {
                UserId = user.Id,
                StudentId = row.StudentId.ToUpperInvariant(),
                DateOfBirth = dateOfBirth,
                Address = Neutralize(row.Address),
                EnrollmentDate = DateTime.UtcNow,
                DepartmentId = departmentId
            });

            if (batchStudents.Count >= ImportConstants.BatchSize)
            {
                await FlushAsync();
            }
        }

        await FlushAsync();
        if (document.UnterminatedQuoteLine is { } openQuoteLine)
        {
            errors.Add(UnterminatedQuote(openQuoteLine));
        }
        return new ImportResult(dataRows, imported, dataRows - imported, errors);
    }

    private static ImportError UnterminatedQuote(int lineNumber) => new(lineNumber,
        "A quoted value opened on this line is never closed; this row and everything after it were not imported.");

    private static Dictionary<string, int>? MapHeader(string[] header, List<ImportError> errors)
    {
        var index = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < header.Length; i++)
        {
            index[header[i].Trim().TrimStart('﻿')] = i;
        }

        var missing = RequiredColumns.Where(c => !index.ContainsKey(c)).ToList();
        if (missing.Count > 0)
        {
            errors.Add(new ImportError(1, $"Missing required column(s): {string.Join(", ", missing)}."));
            return null;
        }
        return index;
    }

    private static StudentImportRow ToRow(int lineNumber, string[] fields, Dictionary<string, int> index)
    {
        string Get(string column) => index[column] < fields.Length ? fields[index[column]].Trim() : string.Empty;
        return new StudentImportRow(lineNumber, Get("StudentId"), Get("FirstName"), Get("LastName"),
            Get("Email"), Get("DateOfBirth"), Get("Address"), Get("DepartmentCode"));
    }

    private static List<string> Validate(
        StudentImportRow row,
        Dictionary<string, Guid> departmentsByCode,
        HashSet<string> knownStudentIds,
        HashSet<string> knownEmails,
        HashSet<string> seenInFile,
        HashSet<string> seenEmailsInFile,
        out Guid departmentId,
        out DateTime dateOfBirth)
    {
        var errors = new List<string>();
        departmentId = Guid.Empty;
        dateOfBirth = default;

        if (string.IsNullOrWhiteSpace(row.StudentId)) errors.Add("StudentId is required.");
        else if (!StudentIdPattern.IsMatch(row.StudentId)) errors.Add($"StudentId '{row.StudentId}' is not valid (expected 2-3 letters followed by 4-6 digits, e.g. SE12345).");
        else if (seenInFile.Contains(row.StudentId)) errors.Add($"StudentId '{row.StudentId}' appears more than once in the file.");
        else if (knownStudentIds.Contains(row.StudentId)) errors.Add($"StudentId '{row.StudentId}' already exists.");

        if (string.IsNullOrWhiteSpace(row.FirstName)) errors.Add("FirstName is required.");
        if (string.IsNullOrWhiteSpace(row.LastName)) errors.Add("LastName is required.");

        if (string.IsNullOrWhiteSpace(row.Email)) errors.Add("Email is required.");
        else if (!EmailPattern.IsMatch(row.Email)) errors.Add($"Email '{row.Email}' is not valid.");
        else if (seenEmailsInFile.Contains(row.Email) || knownEmails.Contains(row.Email)) errors.Add($"Email '{row.Email}' is already used.");

        if (string.IsNullOrWhiteSpace(row.DateOfBirth)) errors.Add("DateOfBirth is required.");
        else if (!DateTime.TryParseExact(row.DateOfBirth, ImportConstants.DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out dateOfBirth))
            errors.Add($"DateOfBirth '{row.DateOfBirth}' must use the format {ImportConstants.DateFormat}.");
        else if (dateOfBirth > DateTime.Today.AddYears(-ImportConstants.MinStudentAgeYears) || dateOfBirth < DateTime.Today.AddYears(-ImportConstants.MaxStudentAgeYears))
            errors.Add($"DateOfBirth '{row.DateOfBirth}' is not plausible for a student.");

        if (string.IsNullOrWhiteSpace(row.DepartmentCode)) errors.Add("DepartmentCode is required.");
        else if (!departmentsByCode.TryGetValue(row.DepartmentCode, out departmentId)) errors.Add($"Department '{row.DepartmentCode}' does not exist.");

        return errors;
    }

    /// <summary>Prefixes a single quote when a text starts with a spreadsheet formula character (CSV injection).</summary>
    internal static string Neutralize(string value) =>
        value.Length > 0 && value[0] is '=' or '+' or '-' or '@' ? "'" + value : value;
}
