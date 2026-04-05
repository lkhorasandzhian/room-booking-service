namespace RoomBookingService.Api.Contracts.Slots;

public sealed class SlotsListResponse
{
    public List<SlotResponse> Slots { get; set; } = [];
}
