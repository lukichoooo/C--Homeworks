using Core.Entities;
using Core.Interfaces;

namespace Infrastructure.Services;

public class VisitBookingValidator : IBookingValidator<Visit>
{
    private const int MIN_HOUR = 10;
    private const int MAX_HOUR = 19;

    public bool Validate(Visit visit)
    {
        return visit.Time > DateTime.Now
            && visit.Time.Hour < MAX_HOUR
            && visit.Time.Hour > MIN_HOUR;
    }
}
