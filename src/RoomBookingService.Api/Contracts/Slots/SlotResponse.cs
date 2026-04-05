namespace RoomBookingService.Api.Contracts.Slots;

public sealed class SlotResponse
{
    public Guid Id { get; set; }
    public Guid RoomId { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
}
