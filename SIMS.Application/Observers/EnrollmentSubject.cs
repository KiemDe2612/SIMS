using SIMS.Application.Interfaces;
using SIMS.Domain.Entities;

namespace SIMS.Application.Observers;

public class EnrollmentSubject
{
    private readonly List<IEnrollmentObserver> _observers = new();

    public void Attach(IEnrollmentObserver observer)
    {
        if (observer != null && !_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void Detach(IEnrollmentObserver observer)
    {
        if (observer != null)
        {
            _observers.Remove(observer);
        }
    }

    public async Task Notify(Enrollment enrollment)
    {
        foreach (var observer in _observers.ToList())
        {
            try
            {
                await observer.OnEnrolled(enrollment);
            }
            catch (Exception)
            {
                // Lỗi trong observer không được làm hỏng việc đăng ký: bắt exception và tiếp tục.
            }
        }
    }
}

