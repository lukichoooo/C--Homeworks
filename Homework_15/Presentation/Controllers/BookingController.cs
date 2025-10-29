using Core.Entities;
using Core.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("[controller]")]
public class BookingController : ControllerBase
{
    private readonly IBookingService<Visit> _bookingService;

    public BookingController(IBookingService<Visit> bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpGet("Bookings")]
    public IActionResult Bookings()
    {
        return Ok(_bookingService.GetBookings().Select(x => x.ToString()));
    }

    [HttpPost("Book")]
    public IActionResult Book(Visit visit)
    {
        var booked = _bookingService.Book(visit);
        if (booked == null)
            return BadRequest("Invalid input");

        return Ok($"{booked.FirstName} has been booked!");
    }
}
