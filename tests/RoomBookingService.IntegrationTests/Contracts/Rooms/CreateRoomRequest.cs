namespace RoomBookingService.IntegrationTests.Contracts.Rooms;

public sealed class CreateRoomRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? Capacity { get; set; }
}
