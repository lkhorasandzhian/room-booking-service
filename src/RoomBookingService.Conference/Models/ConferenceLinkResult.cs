namespace RoomBookingService.Conference.Models;

public sealed record ConferenceLinkResult(
    string Url,
    string Provider,
    DateTime CreatedAtUtc);
