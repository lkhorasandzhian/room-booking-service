namespace RoomBookingService.Api.Contracts.Bookings;

public sealed class CreateBookingResponse
{
    public BookingResponse Booking { get; set; } = default!;
}
