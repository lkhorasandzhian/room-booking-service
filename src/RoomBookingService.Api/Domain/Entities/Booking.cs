namespace RoomBookingService.Api.Domain.Entities;

public class Booking
{
    public Guid Id { get; set; }

    public Guid SlotId { get; set; }
    public Slot Slot { get; set; } = null!;

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public string Status { get; set; } = "active";
    public string? ConferenceLink { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
