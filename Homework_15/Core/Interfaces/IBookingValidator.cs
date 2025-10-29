using Core.Entities;

namespace Core.Interfaces;

public interface IBookingValidator<T>
{
    bool Validate(T visit);
}
