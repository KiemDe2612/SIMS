using SIMS.Application.Interfaces;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;

namespace SIMS.Application.Observers;

public class AuditEnrollmentObserver : IEnrollmentObserver
{
    private readonly IUnitOfWork _unitOfWork;

    public AuditEnrollmentObserver(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task OnEnrolled(Enrollment enrollment)
    {
        if (enrollment == null) return;

        try
        {
            var auditLog = new AuditLog
            {
                UserId = enrollment.StudentId.ToString(),
                Action = "Enroll",
                EntityName = nameof(Enrollment),
                EntityId = enrollment.Id.ToString(),
                Changes = $"{{\"CourseId\":\"{enrollment.CourseId}\",\"SemesterId\":\"{enrollment.SemesterId}\"}}"
            };

            await _unitOfWork.Repository<AuditLog>().AddAsync(auditLog);
            await _unitOfWork.CompleteAsync();
        }
        catch (Exception)
        {
            // Lỗi trong observer không làm hỏng tiến trình chính.
        }
    }
}

