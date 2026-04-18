namespace RoomBookingService.Api.Contracts.Bookings;

public sealed class CreateBookingRequest
{
    public Guid SlotId { get; set; }
    public bool CreateConferenceLink { get; set; } = false;
}
