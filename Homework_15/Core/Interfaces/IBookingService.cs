namespace Core.Interfaces;

public interface IBookingService<T>
{
    T Book(T booking);
    List<T> GetBookings();
}
