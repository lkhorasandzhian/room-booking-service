using FluentAssertions;

using RoomBookingService.Api.Contracts.Schedules;
using RoomBookingService.Api.Domain.Entities;
using RoomBookingService.Api.Domain.Exceptions;
using RoomBookingService.Api.Services.Schedules;
using RoomBookingService.UnitTests.Services.Common;

namespace RoomBookingService.UnitTests.Services.Schedules;

[Trait("Category", "Unit")]
public sealed class ScheduleServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenRoomNotFound()
    {
        using var db = TestDbContextFactory.Create();
        var service = new ScheduleService(db);

        var request = new CreateScheduleRequest
        {
            DaysOfWeek = [1],
            StartTime = "09:00",
            EndTime = "10:00"
        };

        var act = () => service.CreateAsync(Guid.NewGuid(), request);

        await act.Should().ThrowAsync<RoomNotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenScheduleAlreadyExists()
    {
        using var db = TestDbContextFactory.Create();

        var ct = TestContext.Current.CancellationToken;

        var roomId = Guid.NewGuid();
        db.Rooms.Add(new Room { Id = roomId, Name = "Room 1", CreatedAt = DateTime.UtcNow });
        db.Schedules.Add(new Schedule
        {
            Id = Guid.NewGuid(),
            RoomId = roomId,
            DaysOfWeek = [1],
            StartTime = TimeSpan.FromHours(9),
            EndTime = TimeSpan.FromHours(10)
        });

        await db.SaveChangesAsync(ct);

        var service = new ScheduleService(db);

        var request = new CreateScheduleRequest
        {
            DaysOfWeek = [1],
            StartTime = "09:00",
            EndTime = "10:00"
        };

        var act = () => service.CreateAsync(roomId, request);

        await act.Should().ThrowAsync<ScheduleAlreadyExistsException>();
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenStartTimeIsNotEarlierThanEndTime()
    {
        using var db = TestDbContextFactory.Create();

        var ct = TestContext.Current.CancellationToken;

        var roomId = Guid.NewGuid();
        db.Rooms.Add(new Room { Id = roomId, Name = "Room 1", CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync(ct);

        var service = new ScheduleService(db);

        var request = new CreateScheduleRequest
        {
            DaysOfWeek = [1],
            StartTime = "10:00",
            EndTime = "10:00"
        };

        var act = () => service.CreateAsync(roomId, request);

        await act.Should().ThrowAsync<InvalidScheduleException>();
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenDurationIsLessThanThirtyMinutes()
    {
        using var db = TestDbContextFactory.Create();

        var ct = TestContext.Current.CancellationToken;

        var roomId = Guid.NewGuid();
        db.Rooms.Add(new Room { Id = roomId, Name = "Room 1", CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync(ct);

        var service = new ScheduleService(db);

        var request = new CreateScheduleRequest
        {
            DaysOfWeek = [1],
            StartTime = "10:00",
            EndTime = "10:15"
        };

        var act = () => service.CreateAsync(roomId, request);

        await act.Should().ThrowAsync<InvalidScheduleException>();
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateScheduleAndGenerateSlots()
    {
        using var db = TestDbContextFactory.Create();

        var ct = TestContext.Current.CancellationToken;

        var roomId = Guid.NewGuid();
        db.Rooms.Add(new Room { Id = roomId, Name = "Room 1", CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync(ct);

        var service = new ScheduleService(db);

        var request = new CreateScheduleRequest
        {
            DaysOfWeek = [1, 2, 2],
            StartTime = "09:00",
            EndTime = "10:00"
        };

        var result = await service.CreateAsync(roomId, request);

        result.RoomId.Should().Be(roomId);
        result.DaysOfWeek.Should().Equal([1, 2]);
        result.StartTime.Should().Be("09:00");
        result.EndTime.Should().Be("10:00");

        db.Schedules.Should().ContainSingle();
        db.Slots.Count().Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenRequestIsNull()
    {
        using var db = TestDbContextFactory.Create();
        var service = new ScheduleService(db);

        var act = () => service.CreateAsync(Guid.NewGuid(), null!);

        await act.Should().ThrowAsync<InvalidScheduleException>();
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenDaysOfWeekIsEmpty()
    {
        using var db = TestDbContextFactory.Create();
        var service = new ScheduleService(db);

        var request = new CreateScheduleRequest
        {
            DaysOfWeek = [],
            StartTime = "09:00",
            EndTime = "10:00"
        };

        var act = () => service.CreateAsync(Guid.NewGuid(), request);

        await act.Should().ThrowAsync<InvalidScheduleException>();
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenDaysOfWeekContainsInvalidValue()
    {
        using var db = TestDbContextFactory.Create();
        var service = new ScheduleService(db);

        var request = new CreateScheduleRequest
        {
            DaysOfWeek = [0, 1],
            StartTime = "09:00",
            EndTime = "10:00"
        };

        var act = () => service.CreateAsync(Guid.NewGuid(), request);

        await act.Should().ThrowAsync<InvalidScheduleException>();
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenStartTimeIsMissing()
    {
        using var db = TestDbContextFactory.Create();
        var service = new ScheduleService(db);

        var request = new CreateScheduleRequest
        {
            DaysOfWeek = [1],
            StartTime = "",
            EndTime = "10:00"
        };

        var act = () => service.CreateAsync(Guid.NewGuid(), request);

        await act.Should().ThrowAsync<InvalidScheduleException>();
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenEndTimeIsMissing()
    {
        using var db = TestDbContextFactory.Create();
        var service = new ScheduleService(db);

        var request = new CreateScheduleRequest
        {
            DaysOfWeek = [1],
            StartTime = "09:00",
            EndTime = ""
        };

        var act = () => service.CreateAsync(Guid.NewGuid(), request);

        await act.Should().ThrowAsync<InvalidScheduleException>();
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenTimeFormatIsInvalid()
    {
        using var db = TestDbContextFactory.Create();

        var ct = TestContext.Current.CancellationToken;

        var roomId = Guid.NewGuid();
        db.Rooms.Add(new Room
        {
            Id = roomId,
            Name = "Room 1",
            CreatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync(ct);

        var service = new ScheduleService(db);

        var request = new CreateScheduleRequest
        {
            DaysOfWeek = [1],
            StartTime = "9",
            EndTime = "10:00"
        };

        var act = () => service.CreateAsync(roomId, request);

        await act.Should().ThrowAsync<InvalidScheduleException>();
    }
}
