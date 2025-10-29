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
        return Ok("Here is List of bookings!");
    }

    [HttpPost("Book")]
    public IActionResult Book(Visit visit)
    {
        return Ok(_bookingService.Book(visit).ToString() + " has been booked!");
    }
}
