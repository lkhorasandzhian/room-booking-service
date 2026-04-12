using System.Security.Cryptography;
using System.Text;

using RoomBookingService.Conference.Abstractions;
using RoomBookingService.Conference.Errors;
using RoomBookingService.Conference.Models;

namespace RoomBookingService.Conference.Services;

public sealed class FakeConferenceLinkService : IConferenceLinkService
{
    public Task<ConferenceLinkResult> CreateLinkAsync(
        ConferenceLinkRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.RoomName.Contains("fail", StringComparison.OrdinalIgnoreCase))
        {
            throw new ConferenceServiceUnavailableException("Conference service is temporarily unavailable.");
        }

        var token = GenerateLinkToken(request);

        var result = new ConferenceLinkResult(
            Url: $"{ConferenceConstants.BaseUrl}/{token}",
            Provider: "fake-conference",
            CreatedAtUtc: DateTime.UtcNow);

        return Task.FromResult(result);
    }

    private static string GenerateLinkToken(ConferenceLinkRequest request)
    {
        var raw = string.Join('|',
            request.BookingId.ToString("N"),
            request.SlotId.ToString("N"),
            request.UserId.ToString("N"),
            request.StartUtc.ToUniversalTime().ToString("O"),
            request.EndUtc.ToUniversalTime().ToString("O"),
            request.RoomName.Trim());

        var bytes = Encoding.UTF8.GetBytes(raw);
        var hash = SHA256.HashData(bytes);
        var hex = Convert.ToHexString(hash).ToLowerInvariant();

        return hex[..24];
    }
}
