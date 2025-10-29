using Core.Entities;
using Core.Interfaces;

namespace Infrastructure.Services;

public class VisitBookingService : IBookingService<Visit>
{
    public Visit Book(Visit booking) =>
        new Visit
        {
            FirstName = "Luka",
            LastName = "Khundadze",
            Doctor = "Doc",
            Time = DateTime.Now,
        };

    public List<Visit> GetBookings()
    {
        return new List<Visit>();
    }
}
