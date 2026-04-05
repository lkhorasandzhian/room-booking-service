namespace RoomBookingService.Api.Contracts.Bookings;

public sealed class CancelBookingResponse
{
    public BookingResponse Booking { get; set; } = default!;
}
