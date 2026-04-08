namespace RoomBookingService.IntegrationTests.Contracts.Slots;

public sealed class SlotDto
{
    public Guid Id { get; set; }
    public Guid RoomId { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
}
