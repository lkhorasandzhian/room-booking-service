namespace RoomBookingService.Api.Domain.Entities;

public class Room
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public int? Capacity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Schedule? Schedule { get; set; }
    public List<Slot> Slots { get; set; } = [];
}
