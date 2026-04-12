using RoomBookingService.IntegrationTests.Common;
using RoomBookingService.IntegrationTests.Contracts.Bookings;
using RoomBookingService.IntegrationTests.Contracts.Rooms;
using RoomBookingService.IntegrationTests.Contracts.Schedules;
using RoomBookingService.IntegrationTests.Contracts.Slots;
using RoomBookingService.IntegrationTests.Fixtures;
using RoomBookingService.IntegrationTests.Helpers;

namespace RoomBookingService.IntegrationTests.Tests.Booking;

[Trait("Category", "Integration")]
public sealed class ConferenceLinkBookingTests : IAsyncLifetime
{
    private readonly PostgresContainerFixture _postgresFixture;
    private CustomWebApplicationFactory _factory = default!;
    private HttpClient _client = default!;

    public ConferenceLinkBookingTests()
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
    public async Task CreateBooking_ShouldReturnConferenceLink_WhenRequested()
    {
        var ct = TestContext.Current.CancellationToken;

        var adminToken = await AuthHelper.GetTokenAsync(_client, TestConstants.AdminRole);
        _client.SetBearerToken(adminToken);

        var createRoomResponse = await _client.PostAsJsonAsync(
            "/rooms/create",
            new CreateRoomRequest
            {
                Name = "Conference Link Test Room",
                Description = "Room for conference link integration test",
                Capacity = 10
            },
            ct);

        createRoomResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var roomResponse = await createRoomResponse.Content.ReadFromJsonAsync<RoomResponse>(cancellationToken: ct);
        roomResponse.Should().NotBeNull();
        roomResponse.Room.Id.Should().NotBe(Guid.Empty);

        var targetDate = FindNextMatchingDateUtc(DayOfWeek.Wednesday);

        var createScheduleResponse = await _client.PostAsJsonAsync(
            $"/rooms/{roomResponse.Room.Id}/schedule/create",
            new CreateScheduleRequest
            {
                RoomId = roomResponse.Room.Id,
                DaysOfWeek = [3],
                StartTime = "11:00",
                EndTime = "12:00"
            },
            ct);

        createScheduleResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var slotsResponse = await _client.GetAsync(
            $"/rooms/{roomResponse.Room.Id}/slots/list?date={targetDate:yyyy-MM-dd}",
            ct);

        slotsResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var slots = await slotsResponse.Content.ReadFromJsonAsync<SlotsResponse>(cancellationToken: ct);
        slots.Should().NotBeNull();
        slots.Slots.Should().NotBeEmpty();

        var slot = slots.Slots
            .OrderBy(x => x.Start)
            .First();

        var userToken = await AuthHelper.GetTokenAsync(_client, TestConstants.UserRole);
        _client.SetBearerToken(userToken);

        var createBookingResponse = await _client.PostAsJsonAsync(
            "/bookings/create",
            new CreateBookingRequest
            {
                SlotId = slot.Id,
                CreateConferenceLink = true
            },
            ct);

        createBookingResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var bookingResponse = await createBookingResponse.Content.ReadFromJsonAsync<BookingResponse>(cancellationToken: ct);
        bookingResponse.Should().NotBeNull();
        bookingResponse!.Booking.Id.Should().NotBe(Guid.Empty);
        bookingResponse.Booking.SlotId.Should().Be(slot.Id);
        bookingResponse.Booking.Status.Should().Be("active");
        bookingResponse.Booking.ConferenceLink.Should().NotBeNullOrWhiteSpace();
        bookingResponse.Booking.ConferenceLink.Should().StartWith("https://");
    }

    [Fact]
    public async Task CreateBooking_ShouldGenerateDifferentConferenceLinks_ForDifferentBookings()
    {
        var ct = TestContext.Current.CancellationToken;

        var adminToken = await AuthHelper.GetTokenAsync(_client, TestConstants.AdminRole);
        _client.SetBearerToken(adminToken);

        var createRoomResponse = await _client.PostAsJsonAsync(
            "/rooms/create",
            new CreateRoomRequest
            {
                Name = "Conference Link Test Room",
                Capacity = 10
            },
            ct);

        var room = (await createRoomResponse.Content.ReadFromJsonAsync<RoomResponse>(cancellationToken: ct))!.Room;

        var targetDate = FindNextMatchingDateUtc(DayOfWeek.Thursday);

        await _client.PostAsJsonAsync(
            $"/rooms/{room.Id}/schedule/create",
            new CreateScheduleRequest
            {
                RoomId = room.Id,
                DaysOfWeek = [4],
                StartTime = "10:00",
                EndTime = "12:00"
            },
            ct);

        var slotsResponse = await _client.GetAsync(
            $"/rooms/{room.Id}/slots/list?date={targetDate:yyyy-MM-dd}",
            ct);

        var slots = (await slotsResponse.Content.ReadFromJsonAsync<SlotsResponse>(cancellationToken: ct))!.Slots
            .OrderBy(x => x.Start)
            .ToList();

        slots.Count.Should().BeGreaterThanOrEqualTo(2);

        var userToken = await AuthHelper.GetTokenAsync(_client, TestConstants.UserRole);
        _client.SetBearerToken(userToken);

        // Первая бронь.
        var firstBookingResponse = await _client.PostAsJsonAsync(
            "/bookings/create",
            new CreateBookingRequest
            {
                SlotId = slots[0].Id,
                CreateConferenceLink = true
            },
            ct);

        var firstBooking = await firstBookingResponse.Content.ReadFromJsonAsync<BookingResponse>(cancellationToken: ct);

        // Вторая бронь (другой слот).
        var secondBookingResponse = await _client.PostAsJsonAsync(
            "/bookings/create",
            new CreateBookingRequest
            {
                SlotId = slots[1].Id,
                CreateConferenceLink = true
            },
            ct);

        var secondBooking = await secondBookingResponse.Content.ReadFromJsonAsync<BookingResponse>(cancellationToken: ct);

        var firstLink = firstBooking!.Booking.ConferenceLink;
        var secondLink = secondBooking!.Booking.ConferenceLink;

        firstLink.Should().NotBeNullOrWhiteSpace();
        secondLink.Should().NotBeNullOrWhiteSpace();

        secondLink.Should().NotBe(firstLink);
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
