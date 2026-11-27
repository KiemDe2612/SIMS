using SIMS.Application.DTOs;

namespace SIMS.Application.Interfaces;

/// <summary>Raised after a batch of grades was saved. Observers (audit log, notifications) react without the import service knowing them.</summary>
public interface IGradeObserver
{
    Task OnGradesImportedAsync(GradesImportedEvent eventData);
}

public interface IGradeImportService
{
    /// <summary>
    /// Imports grades for one course from CSV (columns: StudentId, Grade). Grade must be between 0 and 10, or empty to clear the grade.
    /// Only the faculty member assigned to the course (or an administrator) may import; otherwise <see cref="UnauthorizedAccessException"/> is thrown.
    /// </summary>
    Task<ImportResult> ImportAsync(Guid courseId, string actorUserId, bool actorIsAdministrator, Stream csv, CancellationToken cancellationToken = default);
}
