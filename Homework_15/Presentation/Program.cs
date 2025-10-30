using Core.Entities;
using Core.Interfaces;
using Infrastructure.Persistence;
using Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddScoped<IBookingService<Visit>, VisitBookingService>();
builder.Services.AddScoped<IBookingRepo<Visit>, VisitBookingRepo>();
builder.Services.AddScoped<IBookingValidator<Visit>, VisitBookingValidator>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.Use(
    async (context, next) =>
    {
        if (context.Request.Path.ToString().ToLower() == "/booking/book")
        {
            if (builder.Configuration.GetValue<bool>("Booking:BookingNotAllowed"))
            {
                context.Response.StatusCode = 403;
                await context.Response.WriteAsync("Booking is not allowed");
                return;
            }
        }
        await next();
    }
);

app.Run();
