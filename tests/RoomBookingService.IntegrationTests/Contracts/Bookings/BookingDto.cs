namespace RoomBookingService.IntegrationTests.Contracts.Bookings;

public sealed class BookingDto
{
    public Guid Id { get; set; }
    public Guid SlotId { get; set; }
    public Guid UserId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ConferenceLink { get; set; }
    public DateTime? CreatedAt { get; set; }
}
