using System.Text.Json;
using Core.Entities;
using Core.Interfaces;

namespace Infrastructure.Persistence;

public class VisitBookingRepo : IBookingRepo<Visit>
{
    private readonly string _path = "../DB/Bookings.json";

    public Visit Book(Visit booking)
    {
        List<Visit> bookings = GetBookings();
        bookings.Add(booking);
        string json = string.Empty;
        try
        {
            json = JsonSerializer.Serialize(bookings);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        File.WriteAllText(_path, json);
        return booking;
    }

    public List<Visit> GetBookings()
    {
        if (!File.Exists(_path))
            return new List<Visit>();

        string json = File.ReadAllText(_path);
        if (string.IsNullOrWhiteSpace(json))
            return new List<Visit>();

        return JsonSerializer.Deserialize<List<Visit>>(json) ?? new List<Visit>();
    }
}
