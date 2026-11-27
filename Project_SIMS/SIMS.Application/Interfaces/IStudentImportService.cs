using SIMS.Application.DTOs;

namespace SIMS.Application.Interfaces;

public interface IStudentImportService
{
    /// <summary>
    /// Imports students from a CSV stream. Columns: StudentId, FirstName, LastName, Email, DateOfBirth (yyyy-MM-dd), Address, DepartmentCode.
    /// All row errors are collected; valid rows are saved in batches and invalid rows are skipped.
    /// </summary>
    Task<ImportResult> ImportAsync(Stream csv, CancellationToken cancellationToken = default);
}
