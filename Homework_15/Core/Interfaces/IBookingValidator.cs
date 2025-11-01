public interface IBookingValidator<T>
{
    bool Validate(T visit);
}
