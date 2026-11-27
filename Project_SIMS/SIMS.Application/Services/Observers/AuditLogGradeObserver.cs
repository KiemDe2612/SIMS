using System.Text.Json;
using SIMS.Application.DTOs;
using SIMS.Application.Interfaces;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;

namespace SIMS.Application.Services.Observers;

/// <summary>Writes one audit-log entry for every grade import batch.</summary>
public class AuditLogGradeObserver : IGradeObserver
{
    private readonly IUnitOfWork _unitOfWork;

    public AuditLogGradeObserver(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task OnGradesImportedAsync(GradesImportedEvent eventData)
    {
        var audit = new AuditLog
        {
            UserId = eventData.ActorUserId,
            Action = "ImportGrades",
            EntityName = "Course",
            EntityId = eventData.CourseId.ToString(),
            Changes = JsonSerializer.Serialize(new { eventData.CourseCode, eventData.GradesUpdated, eventData.OccurredAtUtc }),
            CreatedAt = eventData.OccurredAtUtc
        };

        await _unitOfWork.Repository<AuditLog>().AddAsync(audit);
        await _unitOfWork.CompleteAsync();
    }
}
