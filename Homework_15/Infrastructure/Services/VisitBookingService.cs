using Core.Entities;
using Core.Interfaces;

namespace Infrastructure.Services;

public class VisitBookingService : IBookingService<Visit>
{
    private IBookingRepo<Visit> _repo;
    private IBookingValidator<Visit> _validator;

    public VisitBookingService(IBookingRepo<Visit> repo, IBookingValidator<Visit> validator)
    {
        _validator = validator;
        _repo = repo;
    }

    public Visit Book(Visit booking)
    {
        if (!_validator.Validate(booking))
            throw new ArgumentException("Invalid booking data.");

        return _repo.Book(booking);
    }

    public List<Visit> GetBookings()
    {
        return _repo.GetBookings();
    }
}
