namespace RoomBookingService.Conference.Models;

public sealed record ConferenceLinkRequest(
    Guid BookingId,
    Guid SlotId,
    Guid UserId,
    DateTime StartUtc,
    DateTime EndUtc,
    string RoomName);
