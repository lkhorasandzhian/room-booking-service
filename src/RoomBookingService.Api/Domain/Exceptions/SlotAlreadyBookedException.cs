namespace RoomBookingService.Api.Domain.Exceptions;

public sealed class SlotAlreadyBookedException(Guid slotId) :
    Exception($"Slot '{slotId}' is already booked.")
{
}
