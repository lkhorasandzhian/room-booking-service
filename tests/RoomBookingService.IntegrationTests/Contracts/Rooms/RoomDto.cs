namespace RoomBookingService.IntegrationTests.Contracts.Rooms;

public sealed class RoomDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? Capacity { get; set; }
    public DateTime? CreatedAt { get; set; }
}
