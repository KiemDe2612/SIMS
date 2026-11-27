namespace SIMS.Application.DTOs;

/// <summary>One problem found in an imported CSV file. <see cref="RowNumber"/> is the line number in the file (header = 1).</summary>
public record ImportError(int RowNumber, string Message);

/// <summary>Outcome of an import: valid rows are saved, invalid rows are skipped and listed in <see cref="Errors"/>.</summary>
public record ImportResult(int Total, int Imported, int Skipped, IReadOnlyList<ImportError> Errors);

/// <summary>A student row after parsing, before validation.</summary>
public record StudentImportRow(
    int RowNumber,
    string StudentId,
    string FirstName,
    string LastName,
    string Email,
    string DateOfBirth,
    string Address,
    string DepartmentCode);
