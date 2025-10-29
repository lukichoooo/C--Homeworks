namespace Core.Interfaces;

public interface IBookingRepo<T>
{
    public T Book(T booking);
    public List<T> GetBookings();
}
