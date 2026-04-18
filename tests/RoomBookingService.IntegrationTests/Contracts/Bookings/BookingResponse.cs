namespace RoomBookingService.IntegrationTests.Contracts.Bookings;

public sealed class BookingResponse
{
    public BookingDto Booking { get; set; } = default!;
}
