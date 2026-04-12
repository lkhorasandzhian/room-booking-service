using System.Security.Cryptography;
using System.Text;

using FluentAssertions;

using RoomBookingService.Conference;
using RoomBookingService.Conference.Models;
using RoomBookingService.Conference.Services;

namespace RoomBookingService.UnitTests.Services.Conference;

[Trait("Category", "Unit")]
public sealed class FakeConferenceLinkServiceTests
{
    [Fact]
    public async Task CreateLinkAsync_ShouldReturnExpectedLink_ForFixedRequest()
    {
        var service = new FakeConferenceLinkService();

        var ct = TestContext.Current.CancellationToken;

        var request = new ConferenceLinkRequest(
            BookingId: Guid.Parse("11111111-1111-1111-1111-111111111111"),
            SlotId: Guid.Parse("22222222-2222-2222-2222-222222222222"),
            UserId: Guid.Parse("33333333-3333-3333-3333-333333333333"),
            StartUtc: new DateTime(2026, 4, 15, 9, 0, 0, DateTimeKind.Utc),
            EndUtc: new DateTime(2026, 4, 15, 9, 30, 0, DateTimeKind.Utc),
            RoomName: "Omega");

        var result = await service.CreateLinkAsync(request, ct);

        var expectedToken = GenerateExpectedToken(request);
        var expectedUrl = $"{ConferenceConstants.BaseUrl}/{expectedToken}";

        result.Url.Should().Be(expectedUrl);
        result.Provider.Should().Be("fake-conference");
        result.CreatedAtUtc.Kind.Should().Be(DateTimeKind.Utc);
    }

    [Fact]
    public async Task CreateLinkAsync_ShouldReturnSameLink_ForSameRequest()
    {
        var service = new FakeConferenceLinkService();

        var ct = TestContext.Current.CancellationToken;

        var request = new ConferenceLinkRequest(
            BookingId: Guid.Parse("11111111-1111-1111-1111-111111111111"),
            SlotId: Guid.Parse("22222222-2222-2222-2222-222222222222"),
            UserId: Guid.Parse("33333333-3333-3333-3333-333333333333"),
            StartUtc: new DateTime(2026, 4, 15, 9, 0, 0, DateTimeKind.Utc),
            EndUtc: new DateTime(2026, 4, 15, 9, 30, 0, DateTimeKind.Utc),
            RoomName: "Omega");

        var first = await service.CreateLinkAsync(request, ct);
        var second = await service.CreateLinkAsync(request, ct);

        first.Url.Should().Be(second.Url);
    }

    private static string GenerateExpectedToken(ConferenceLinkRequest request)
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
