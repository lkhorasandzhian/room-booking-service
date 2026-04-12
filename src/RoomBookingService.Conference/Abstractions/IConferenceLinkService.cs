using RoomBookingService.Conference.Models;

namespace RoomBookingService.Conference.Abstractions;

public interface IConferenceLinkService
{
    Task<ConferenceLinkResult> CreateLinkAsync(
        ConferenceLinkRequest request,
        CancellationToken cancellationToken = default);
}
