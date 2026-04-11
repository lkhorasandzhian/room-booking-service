using RoomBookingService.IntegrationTests.Common;
using RoomBookingService.IntegrationTests.Contracts.Bookings;
using RoomBookingService.IntegrationTests.Contracts.Rooms;
using RoomBookingService.IntegrationTests.Contracts.Schedules;
using RoomBookingService.IntegrationTests.Contracts.Slots;
using RoomBookingService.IntegrationTests.Helpers;
using RoomBookingService.IntegrationTests.Fixtures;

namespace RoomBookingService.IntegrationTests.Tests.Booking;

[Trait("Category", "Integration")]
public sealed class CancelBookingTests : IAsyncLifetime
{
    private readonly PostgresContainerFixture _postgresFixture;
    private CustomWebApplicationFactory _factory = default!;
    private HttpClient _client = default!;

    public CancelBookingTests()
    {
        _postgresFixture = new PostgresContainerFixture();
    }

    async ValueTask IAsyncLifetime.InitializeAsync()
    {
        await _postgresFixture.InitializeAsync();
        _factory = new CustomWebApplicationFactory(_postgresFixture.Container);
        _client = _factory.CreateClient();
    }

    async ValueTask IAsyncDisposable.DisposeAsync()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
        await _postgresFixture.DisposeAsync();
    }

    [Fact]
    public async Task CancelBooking_ShouldBeIdempotent()
    {
        var ct = TestContext.Current.CancellationToken;

        var adminToken = await AuthHelper.GetTokenAsync(_client, TestConstants.AdminRole);
        _client.SetBearerToken(adminToken);

        var createRoomResponse = await _client.PostAsJsonAsync(
            "/rooms/create",
            new CreateRoomRequest
            {
                Name = "Cancel Booking Test Room",
                Capacity = 8
            },
            ct);

        createRoomResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var roomResponse = await createRoomResponse.Content.ReadFromJsonAsync<RoomResponse>(cancellationToken: ct);
        roomResponse.Should().NotBeNull();

        var targetDate = FindNextMatchingDateUtc(DayOfWeek.Tuesday);

        var createScheduleResponse = await _client.PostAsJsonAsync(
            $"/rooms/{roomResponse!.Room.Id}/schedule/create",
            new CreateScheduleRequest
            {
                RoomId = roomResponse.Room.Id,
                DaysOfWeek = [2],
                StartTime = "10:00",
                EndTime = "11:00"
            },
            ct);

        createScheduleResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var slotsResponse = await _client.GetAsync(
            $"/rooms/{roomResponse.Room.Id}/slots/list?date={targetDate:yyyy-MM-dd}",
            ct);

        slotsResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var slots = await slotsResponse.Content.ReadFromJsonAsync<SlotsResponse>(cancellationToken: ct);
        slots.Should().NotBeNull();
        slots!.Slots.Should().NotBeEmpty();

        var slot = slots.Slots.OrderBy(x => x.Start).First();

        var userToken = await AuthHelper.GetTokenAsync(_client, TestConstants.UserRole);
        _client.SetBearerToken(userToken);

        var createBookingResponse = await _client.PostAsJsonAsync(
            "/bookings/create",
            new CreateBookingRequest
            {
                SlotId = slot.Id
            },
            ct);

        createBookingResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var bookingResponse = await createBookingResponse.Content.ReadFromJsonAsync<BookingResponse>(cancellationToken: ct);
        bookingResponse.Should().NotBeNull();

        var bookingId = bookingResponse!.Booking.Id;

        var firstCancelResponse = await _client.PostAsync(
            $"/bookings/{bookingId}/cancel",
            content: null,
            ct);

        firstCancelResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var firstCancelBody = await firstCancelResponse.Content.ReadFromJsonAsync<BookingResponse>(cancellationToken: ct);
        firstCancelBody.Should().NotBeNull();
        firstCancelBody!.Booking.Status.Should().Be("cancelled");

        var secondCancelResponse = await _client.PostAsync(
            $"/bookings/{bookingId}/cancel",
            content: null,
            ct);

        secondCancelResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var secondCancelBody = await secondCancelResponse.Content.ReadFromJsonAsync<BookingResponse>(cancellationToken: ct);
        secondCancelBody.Should().NotBeNull();
        secondCancelBody!.Booking.Status.Should().Be("cancelled");
        secondCancelBody.Booking.Id.Should().Be(bookingId);
    }

    private static DateTime FindNextMatchingDateUtc(DayOfWeek dayOfWeek)
    {
        var date = DateTime.UtcNow.Date.AddDays(1);

        while (date.DayOfWeek != dayOfWeek)
        {
            date = date.AddDays(1);
        }

        return date;
    }
}
