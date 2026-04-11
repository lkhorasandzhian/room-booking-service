using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using RoomBookingService.Api.Controllers;
using RoomBookingService.Api.Contracts.Bookings;
using RoomBookingService.Api.Contracts.Common;
using RoomBookingService.Api.Domain.Constants;
using RoomBookingService.Api.Domain.Exceptions;
using RoomBookingService.Api.Services.Bookings;

namespace RoomBookingService.UnitTests.Controllers;

[Trait("Category", "Unit")]
public sealed class BookingControllerTests
{
    [Fact]
    public async Task Create_ShouldReturn201_WhenBookingCreated()
    {
        var userId = Guid.NewGuid();
        var bookingService = new Mock<IBookingService>();

        bookingService
            .Setup(x => x.CreateAsync(userId, It.IsAny<CreateBookingRequest>()))
            .ReturnsAsync(new BookingResponse
            {
                Id = Guid.NewGuid(),
                SlotId = Guid.NewGuid(),
                UserId = userId,
                Status = BookingStatuses.Active,
                CreatedAt = DateTime.UtcNow
            });

        var controller = CreateController(bookingService.Object, userId);

        var result = await controller.Create(new CreateBookingRequest
        {
            SlotId = Guid.NewGuid()
        });

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(201, objectResult.StatusCode);

        var response = Assert.IsType<CreateBookingResponse>(objectResult.Value);
        Assert.Equal(userId, response.Booking.UserId);
    }

    [Fact]
    public async Task Create_ShouldReturn400_WhenRequestIsInvalid()
    {
        var userId = Guid.NewGuid();
        var bookingService = new Mock<IBookingService>();

        bookingService
            .Setup(x => x.CreateAsync(userId, It.IsAny<CreateBookingRequest>()))
            .ThrowsAsync(new InvalidRequestException("invalid request"));

        var controller = CreateController(bookingService.Object, userId);

        var result = await controller.Create(new CreateBookingRequest());

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var error = Assert.IsType<ErrorResponse>(badRequest.Value);

        Assert.Equal("INVALID_REQUEST", error.Error.Code);
    }

    [Fact]
    public async Task Create_ShouldReturn404_WhenSlotNotFound()
    {
        var userId = Guid.NewGuid();
        var slotId = Guid.NewGuid();
        var bookingService = new Mock<IBookingService>();

        bookingService
            .Setup(x => x.CreateAsync(userId, It.IsAny<CreateBookingRequest>()))
            .ThrowsAsync(new SlotNotFoundException(slotId));

        var controller = CreateController(bookingService.Object, userId);

        var result = await controller.Create(new CreateBookingRequest { SlotId = slotId });

        var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
        var error = Assert.IsType<ErrorResponse>(notFound.Value);

        Assert.Equal("SLOT_NOT_FOUND", error.Error.Code);
    }

    [Fact]
    public async Task Create_ShouldReturn409_WhenSlotAlreadyBooked()
    {
        var userId = Guid.NewGuid();
        var slotId = Guid.NewGuid();
        var bookingService = new Mock<IBookingService>();

        bookingService
            .Setup(x => x.CreateAsync(userId, It.IsAny<CreateBookingRequest>()))
            .ThrowsAsync(new SlotAlreadyBookedException(slotId));

        var controller = CreateController(bookingService.Object, userId);

        var result = await controller.Create(new CreateBookingRequest { SlotId = slotId });

        var conflict = Assert.IsType<ConflictObjectResult>(result.Result);
        var error = Assert.IsType<ErrorResponse>(conflict.Value);

        Assert.Equal("SLOT_ALREADY_BOOKED", error.Error.Code);
    }

    [Fact]
    public async Task My_ShouldReturn200_WithBookings()
    {
        var userId = Guid.NewGuid();
        var bookingService = new Mock<IBookingService>();

        bookingService
            .Setup(x => x.GetMyFutureBookingsAsync(userId))
            .ReturnsAsync(new List<BookingResponse>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    SlotId = Guid.NewGuid(),
                    UserId = userId,
                    Status = BookingStatuses.Active,
                    CreatedAt = DateTime.UtcNow
                }
            });

        var controller = CreateController(bookingService.Object, userId);

        var result = await controller.My();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<MyBookingsResponse>(okResult.Value);

        Assert.Single(response.Bookings);
        Assert.Equal(userId, response.Bookings[0].UserId);
    }

    [Fact]
    public async Task Cancel_ShouldReturn200_WhenCancelled()
    {
        var userId = Guid.NewGuid();
        var bookingId = Guid.NewGuid();
        var bookingService = new Mock<IBookingService>();

        bookingService
            .Setup(x => x.CancelAsync(bookingId, userId))
            .ReturnsAsync(new BookingResponse
            {
                Id = bookingId,
                SlotId = Guid.NewGuid(),
                UserId = userId,
                Status = BookingStatuses.Cancelled,
                CreatedAt = DateTime.UtcNow
            });

        var controller = CreateController(bookingService.Object, userId);

        var result = await controller.Cancel(bookingId);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<CancelBookingResponse>(okResult.Value);

        Assert.Equal(BookingStatuses.Cancelled, response.Booking.Status);
    }

    [Fact]
    public async Task Cancel_ShouldReturn404_WhenBookingNotFound()
    {
        var userId = Guid.NewGuid();
        var bookingId = Guid.NewGuid();
        var bookingService = new Mock<IBookingService>();

        bookingService
            .Setup(x => x.CancelAsync(bookingId, userId))
            .ThrowsAsync(new BookingNotFoundException(bookingId));

        var controller = CreateController(bookingService.Object, userId);

        var result = await controller.Cancel(bookingId);

        var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
        var error = Assert.IsType<ErrorResponse>(notFound.Value);

        Assert.Equal("BOOKING_NOT_FOUND", error.Error.Code);
    }

    [Fact]
    public async Task Cancel_ShouldReturn403_WhenForbidden()
    {
        var userId = Guid.NewGuid();
        var bookingId = Guid.NewGuid();
        var bookingService = new Mock<IBookingService>();

        bookingService
            .Setup(x => x.CancelAsync(bookingId, userId))
            .ThrowsAsync(new ForbiddenBookingActionException("cannot cancel another user's booking"));

        var controller = CreateController(bookingService.Object, userId);

        var result = await controller.Cancel(bookingId);

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(403, objectResult.StatusCode);

        var error = Assert.IsType<ErrorResponse>(objectResult.Value);
        Assert.Equal("FORBIDDEN", error.Error.Code);
    }

    [Fact]
    public async Task List_ShouldReturn400_WhenPaginationIsInvalid()
    {
        var bookingService = new Mock<IBookingService>();
        var controller = CreateController(bookingService.Object, Guid.NewGuid());

        var result = await controller.List(0, 20);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var error = Assert.IsType<ErrorResponse>(badRequest.Value);

        Assert.Equal("INVALID_REQUEST", error.Error.Code);
    }

    [Fact]
    public async Task List_ShouldReturn200_WhenPaginationIsValid()
    {
        var bookingService = new Mock<IBookingService>();
        bookingService
            .Setup(x => x.GetAllAsync(1, 20))
            .ReturnsAsync((
                new List<BookingResponse>
                {
                    new()
                    {
                        Id = Guid.NewGuid(),
                        SlotId = Guid.NewGuid(),
                        UserId = Guid.NewGuid(),
                        Status = BookingStatuses.Active,
                        CreatedAt = DateTime.UtcNow
                    }
                },
                1));

        var controller = CreateController(bookingService.Object, Guid.NewGuid());

        var result = await controller.List(1, 20);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<BookingsListResponse>(okResult.Value);

        Assert.Single(response.Bookings);
        Assert.Equal(1, response.Pagination.Total);
    }

    [Fact]
    public async Task Create_ShouldThrow_WhenUserIdClaimIsMissing()
    {
        var bookingService = new Mock<IBookingService>();
        var controller = new BookingController(bookingService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity())
                }
            }
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            controller.Create(new CreateBookingRequest { SlotId = Guid.NewGuid() }));
    }

    private static BookingController CreateController(IBookingService bookingService, Guid userId)
    {
        var controller = new BookingController(bookingService);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(
                    new ClaimsIdentity(
                        [new Claim("user_id", userId.ToString())],
                        "TestAuth"))
            }
        };

        return controller;
    }
}
