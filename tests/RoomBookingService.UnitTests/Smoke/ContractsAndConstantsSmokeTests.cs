using RoomBookingService.Api.Contracts.Auth;
using RoomBookingService.Api.Contracts.Bookings;
using RoomBookingService.Api.Contracts.Common;
using RoomBookingService.Api.Contracts.Rooms;
using RoomBookingService.Api.Contracts.Schedules;
using RoomBookingService.Api.Contracts.Slots;
using RoomBookingService.Api.Domain.Constants;
using RoomBookingService.Api.Domain.Entities;

namespace RoomBookingService.UnitTests.Smoke;

[Trait("Category", "Unit")]
public sealed class ContractsAndConstantsSmokeTests
{
    [Fact]
    public void Roles_IsValid_ShouldWorkForKnownValues()
    {
        Assert.True(Roles.IsValid(Roles.Admin));
        Assert.True(Roles.IsValid(Roles.User));
        Assert.False(Roles.IsValid("manager"));
    }

    [Fact]
    public void SystemUsers_ShouldExposeFixedIds()
    {
        Assert.NotEqual(Guid.Empty, SystemUsers.AdminId);
        Assert.NotEqual(Guid.Empty, SystemUsers.UserId);
        Assert.NotEqual(SystemUsers.AdminId, SystemUsers.UserId);
    }

    [Fact]
    public void ErrorResponse_Create_ShouldFillFields()
    {
        var response = ErrorResponse.Create("INVALID_REQUEST", "bad request");

        Assert.Equal("INVALID_REQUEST", response.Error.Code);
        Assert.Equal("bad request", response.Error.Message);
    }

    [Fact]
    public void AuthContracts_ShouldStoreValues()
    {
        var request = new DummyLoginRequest
        {
            Role = "admin"
        };

        var response = new TokenResponse
        {
            Token = "token"
        };

        Assert.Equal("admin", request.Role);
        Assert.Equal("token", response.Token);
    }

    [Fact]
    public void BookingResponseWrappers_ShouldStoreValues()
    {
        var booking = new BookingResponse
        {
            Id = Guid.NewGuid(),
            SlotId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Status = "active",
            CreatedAt = DateTime.UtcNow
        };

        var create = new CreateBookingResponse { Booking = booking };
        var cancel = new CancelBookingResponse { Booking = booking };
        var my = new MyBookingsResponse { Bookings = new List<BookingResponse> { booking } };
        var list = new BookingsListResponse
        {
            Bookings = new List<BookingResponse> { booking },
            Pagination = new PaginationResponse
            {
                Page = 1,
                PageSize = 20,
                Total = 1
            }
        };

        Assert.Equal(booking.Id, create.Booking.Id);
        Assert.Equal(booking.Id, cancel.Booking.Id);
        Assert.Single(my.Bookings);
        Assert.Equal(1, list.Pagination.Total);
    }

    [Fact]
    public void RoomAndScheduleWrappers_ShouldStoreValues()
    {
        var room = new RoomResponse
        {
            Id = Guid.NewGuid(),
            Name = "Room A",
            Description = "Desc",
            Capacity = 4,
            CreatedAt = DateTime.UtcNow
        };

        var roomsList = new RoomsListResponse
        {
            Rooms = new List<RoomResponse> { room }
        };

        var createRoom = new CreateRoomResponse
        {
            Room = room
        };

        var schedule = new ScheduleResponse
        {
            Id = Guid.NewGuid(),
            RoomId = room.Id,
            DaysOfWeek = new List<int> { 1, 2 },
            StartTime = "09:00",
            EndTime = "10:00"
        };

        var createSchedule = new CreateScheduleResponse
        {
            Schedule = schedule
        };

        Assert.Single(roomsList.Rooms);
        Assert.Equal(room.Id, createRoom.Room.Id);
        Assert.Equal(room.Id, createSchedule.Schedule.RoomId);
    }

    [Fact]
    public void SlotsWrapper_ShouldStoreValues()
    {
        var slot = new SlotResponse
        {
            Id = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            Start = DateTime.UtcNow,
            End = DateTime.UtcNow.AddMinutes(30)
        };

        var response = new SlotsListResponse
        {
            Slots = new List<SlotResponse> { slot }
        };

        Assert.Single(response.Slots);
        Assert.Equal(slot.Id, response.Slots[0].Id);
    }

    [Fact]
    public void UserEntity_ShouldStoreValues()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "user@test.local",
            Role = Roles.User,
            CreatedAt = DateTime.UtcNow
        };

        Assert.Equal("user@test.local", user.Email);
        Assert.Equal(Roles.User, user.Role);
    }
}
