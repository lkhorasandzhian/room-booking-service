namespace RoomBookingService.Api.Contracts.Bookings;

public sealed class MyBookingsResponse
{
    public List<BookingResponse> Bookings { get; set; } = [];
}
