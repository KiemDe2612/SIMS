using SIMS.Domain.Entities;

namespace SIMS.Application.Interfaces;

public interface IEnrollmentObserver
{
    Task OnEnrolled(Enrollment enrollment);
}

