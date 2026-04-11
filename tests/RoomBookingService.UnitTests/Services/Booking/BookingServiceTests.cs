using FluentAssertions;
using RoomBookingService.Api.Contracts.Bookings;
using RoomBookingService.Api.Domain.Constants;
using RoomBookingService.Api.Domain.Entities;
using RoomBookingService.Api.Domain.Exceptions;
using RoomBookingService.Api.Services.Bookings;
using RoomBookingService.UnitTests.Services.Common;

namespace RoomBookingService.UnitTests.Services.Booking;

[Trait("Category", "Unit")]
public sealed class BookingServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenRequestIsNull()
    {
        using var db = TestDbContextFactory.Create();
        var service = new BookingService(db);

        var act = () => service.CreateAsync(Guid.NewGuid(), null!);

        await act.Should().ThrowAsync<InvalidRequestException>();
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenSlotIdIsEmpty()
    {
        using var db = TestDbContextFactory.Create();
        var service = new BookingService(db);

        var request = new CreateBookingRequest { SlotId = Guid.Empty };

        var act = () => service.CreateAsync(Guid.NewGuid(), request);

        await act.Should().ThrowAsync<InvalidRequestException>();
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenSlotNotFound()
    {
        using var db = TestDbContextFactory.Create();
        var service = new BookingService(db);

        var request = new CreateBookingRequest { SlotId = Guid.NewGuid() };

        var act = () => service.CreateAsync(Guid.NewGuid(), request);

        await act.Should().ThrowAsync<SlotNotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenSlotInPast()
    {
        using var db = TestDbContextFactory.Create();

        var ct = TestContext.Current.CancellationToken;

        var slot = new Slot
        {
            Id = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            Start = DateTime.UtcNow.AddHours(-2),
            End = DateTime.UtcNow.AddHours(-1)
        };

        db.Slots.Add(slot);
        await db.SaveChangesAsync(ct);

        var service = new BookingService(db);
        var request = new CreateBookingRequest { SlotId = slot.Id };

        var act = () => service.CreateAsync(Guid.NewGuid(), request);

        await act.Should().ThrowAsync<InvalidRequestException>();
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenSlotAlreadyBooked()
    {
        using var db = TestDbContextFactory.Create();

        var ct = TestContext.Current.CancellationToken;

        var slot = new Slot
        {
            Id = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            Start = DateTime.UtcNow.AddHours(1),
            End = DateTime.UtcNow.AddHours(2)
        };

        db.Slots.Add(slot);
        db.Bookings.Add(new Api.Domain.Entities.Booking
        {
            Id = Guid.NewGuid(),
            SlotId = slot.Id,
            UserId = Guid.NewGuid(),
            Status = BookingStatuses.Active,
            CreatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync(ct);

        var service = new BookingService(db);
        var request = new CreateBookingRequest { SlotId = slot.Id };

        var act = () => service.CreateAsync(Guid.NewGuid(), request);

        await act.Should().ThrowAsync<SlotAlreadyBookedException>();
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateBooking_WhenRequestIsValid()
    {
        using var db = TestDbContextFactory.Create();

        var ct = TestContext.Current.CancellationToken;

        var userId = Guid.NewGuid();
        var slot = new Slot
        {
            Id = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            Start = DateTime.UtcNow.AddHours(1),
            End = DateTime.UtcNow.AddHours(2)
        };

        db.Slots.Add(slot);
        await db.SaveChangesAsync(ct);

        var service = new BookingService(db);
        var request = new CreateBookingRequest { SlotId = slot.Id };

        var result = await service.CreateAsync(userId, request);

        result.Id.Should().NotBe(Guid.Empty);
        result.SlotId.Should().Be(slot.Id);
        result.UserId.Should().Be(userId);
        result.Status.Should().Be(BookingStatuses.Active);

        db.Bookings.Should().ContainSingle();
    }

    [Fact]
    public async Task GetMyFutureBookingsAsync_ShouldReturnOnlyFutureActiveBookingsOfUser()
    {
        using var db = TestDbContextFactory.Create();

        var ct = TestContext.Current.CancellationToken;

        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();

        var futureSlot = new Slot
        {
            Id = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            Start = DateTime.UtcNow.AddHours(2),
            End = DateTime.UtcNow.AddHours(3)
        };

        var pastSlot = new Slot
        {
            Id = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            Start = DateTime.UtcNow.AddHours(-3),
            End = DateTime.UtcNow.AddHours(-2)
        };

        var anotherFutureSlot = new Slot
        {
            Id = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            Start = DateTime.UtcNow.AddHours(4),
            End = DateTime.UtcNow.AddHours(5)
        };

        db.Slots.AddRange(futureSlot, pastSlot, anotherFutureSlot);

        db.Bookings.AddRange(
            new Api.Domain.Entities.Booking
            {
                Id = Guid.NewGuid(),
                SlotId = futureSlot.Id,
                UserId = userId,
                Status = BookingStatuses.Active,
                CreatedAt = DateTime.UtcNow
            },
            new Api.Domain.Entities.Booking
            {
                Id = Guid.NewGuid(),
                SlotId = pastSlot.Id,
                UserId = userId,
                Status = BookingStatuses.Active,
                CreatedAt = DateTime.UtcNow
            },
            new Api.Domain.Entities.Booking
            {
                Id = Guid.NewGuid(),
                SlotId = anotherFutureSlot.Id,
                UserId = userId,
                Status = BookingStatuses.Cancelled,
                CreatedAt = DateTime.UtcNow
            },
            new Api.Domain.Entities.Booking
            {
                Id = Guid.NewGuid(),
                SlotId = anotherFutureSlot.Id,
                UserId = otherUserId,
                Status = BookingStatuses.Active,
                CreatedAt = DateTime.UtcNow
            });

        await db.SaveChangesAsync(ct);

        var service = new BookingService(db);

        var result = await service.GetMyFutureBookingsAsync(userId);

        result.Should().HaveCount(1);
        result[0].SlotId.Should().Be(futureSlot.Id);
    }

    [Fact]
    public async Task CancelAsync_ShouldThrow_WhenBookingNotFound()
    {
        using var db = TestDbContextFactory.Create();
        var service = new BookingService(db);

        var act = () => service.CancelAsync(Guid.NewGuid(), Guid.NewGuid());

        await act.Should().ThrowAsync<BookingNotFoundException>();
    }

    [Fact]
    public async Task CancelAsync_ShouldThrow_WhenBookingBelongsToAnotherUser()
    {
        using var db = TestDbContextFactory.Create();

        var ct = TestContext.Current.CancellationToken;

        var booking = new Api.Domain.Entities.Booking
        {
            Id = Guid.NewGuid(),
            SlotId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Status = BookingStatuses.Active,
            CreatedAt = DateTime.UtcNow
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync(ct);

        var service = new BookingService(db);

        var act = () => service.CancelAsync(booking.Id, Guid.NewGuid());

        await act.Should().ThrowAsync<ForbiddenBookingActionException>();
    }

    [Fact]
    public async Task CancelAsync_ShouldBeIdempotent()
    {
        using var db = TestDbContextFactory.Create();

        var ct = TestContext.Current.CancellationToken;

        var userId = Guid.NewGuid();
        var booking = new Api.Domain.Entities.Booking
        {
            Id = Guid.NewGuid(),
            SlotId = Guid.NewGuid(),
            UserId = userId,
            Status = BookingStatuses.Active,
            CreatedAt = DateTime.UtcNow
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync(ct);

        var service = new BookingService(db);

        var first = await service.CancelAsync(booking.Id, userId);
        var second = await service.CancelAsync(booking.Id, userId);

        first.Status.Should().Be(BookingStatuses.Cancelled);
        second.Status.Should().Be(BookingStatuses.Cancelled);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnPagedBookingsAndTotal()
    {
        using var db = TestDbContextFactory.Create();

        var ct = TestContext.Current.CancellationToken;

        for (var i = 0; i < 3; i++)
        {
            db.Bookings.Add(new Api.Domain.Entities.Booking
            {
                Id = Guid.NewGuid(),
                SlotId = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                Status = BookingStatuses.Active,
                CreatedAt = DateTime.UtcNow.AddMinutes(i)
            });
        }

        await db.SaveChangesAsync(ct);

        var service = new BookingService(db);

        var (bookings, total) = await service.GetAllAsync(1, 2);

        total.Should().Be(3);
        bookings.Should().HaveCount(2);
    }
}
