namespace RoomBookingService.Api.Domain.Exceptions;

public sealed class SlotNotFoundException(Guid slotId) :
    Exception($"Slot '{slotId}' was not found.")
{
}
