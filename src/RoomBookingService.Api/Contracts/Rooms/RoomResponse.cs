namespace RoomBookingService.Api.Contracts.Rooms;

public class RoomResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public int? Capacity { get; set; }
    public DateTime? CreatedAt { get; set; }
}
