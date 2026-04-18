namespace RoomBookingService.Api.Contracts.Bookings;

public sealed class BookingResponse
{
    public Guid Id { get; set; }
    public Guid SlotId { get; set; }
    public Guid UserId { get; set; }
    public string Status { get; set; } = default!;
    public string? ConferenceLink { get; set; }
    public DateTime? CreatedAt { get; set; }
}
