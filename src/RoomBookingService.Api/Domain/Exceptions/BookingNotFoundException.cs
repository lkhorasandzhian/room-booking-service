namespace RoomBookingService.Api.Domain.Exceptions;

public sealed class BookingNotFoundException(Guid bookingId) :
    Exception($"Booking '{bookingId}' was not found.")
{
}
