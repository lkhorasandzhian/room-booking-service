using FluentAssertions;

using RoomBookingService.Api.Domain.Constants;
using RoomBookingService.Api.Domain.Entities;
using RoomBookingService.Api.Domain.Exceptions;
using RoomBookingService.Api.Services.Slots;
using RoomBookingService.UnitTests.Services.Common;

namespace RoomBookingService.UnitTests.Services.Slots;

[Trait("Category", "Unit")]
public sealed class SlotServiceTests
{
    [Fact]
    public async Task GetAvailableSlotsAsync_ShouldThrow_WhenRoomNotFound()
    {
        using var db = TestDbContextFactory.Create();
        var service = new SlotService(db);

        var act = () => service.GetAvailableSlotsAsync(Guid.NewGuid(), DateOnly.FromDateTime(DateTime.UtcNow));

        await act.Should().ThrowAsync<RoomNotFoundException>();
    }

    [Fact]
    public async Task GetAvailableSlotsAsync_ShouldReturnEmpty_WhenScheduleDoesNotExist()
    {
        using var db = TestDbContextFactory.Create();

        var ct = TestContext.Current.CancellationToken;

        var roomId = Guid.NewGuid();
        db.Rooms.Add(new Room { Id = roomId, Name = "Room 1", CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync(ct);

        var service = new SlotService(db);

        var result = await service.GetAvailableSlotsAsync(roomId, DateOnly.FromDateTime(DateTime.UtcNow));

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAvailableSlotsAsync_ShouldReturnOnlyFreeSlotsForSpecifiedDate()
    {
        using var db = TestDbContextFactory.Create();

        var ct = TestContext.Current.CancellationToken;

        var roomId = Guid.NewGuid();
        var targetDate = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(1));
        var dayStart = targetDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        db.Rooms.Add(new Room { Id = roomId, Name = "Room 1", CreatedAt = DateTime.UtcNow });
        db.Schedules.Add(new Schedule
        {
            Id = Guid.NewGuid(),
            RoomId = roomId,
            DaysOfWeek = [1],
            StartTime = TimeSpan.FromHours(9),
            EndTime = TimeSpan.FromHours(10)
        });

        var freeSlot = new Slot
        {
            Id = Guid.NewGuid(),
            RoomId = roomId,
            Start = dayStart.AddHours(9),
            End = dayStart.AddHours(9.5)
        };

        var bookedSlot = new Slot
        {
            Id = Guid.NewGuid(),
            RoomId = roomId,
            Start = dayStart.AddHours(10),
            End = dayStart.AddHours(10.5)
        };

        var anotherDaySlot = new Slot
        {
            Id = Guid.NewGuid(),
            RoomId = roomId,
            Start = dayStart.AddDays(1).AddHours(9),
            End = dayStart.AddDays(1).AddHours(9.5)
        };

        db.Slots.AddRange(freeSlot, bookedSlot, anotherDaySlot);

        db.Bookings.Add(new Api.Domain.Entities.Booking
        {
            Id = Guid.NewGuid(),
            SlotId = bookedSlot.Id,
            UserId = Guid.NewGuid(),
            Status = BookingStatuses.Active,
            CreatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync(ct);

        var service = new SlotService(db);

        var result = await service.GetAvailableSlotsAsync(roomId, targetDate);

        result.Should().HaveCount(1);
        result[0].Id.Should().Be(freeSlot.Id);
    }
}
