using RoomBookingService.Api.Contracts.Slots;

namespace RoomBookingService.Api.Services.Slots;

public interface ISlotService
{
    Task<List<SlotResponse>> GetAvailableSlotsAsync(Guid roomId, DateOnly date);
}
