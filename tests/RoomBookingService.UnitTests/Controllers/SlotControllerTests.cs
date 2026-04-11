using Microsoft.AspNetCore.Mvc;
using Moq;
using RoomBookingService.Api.Controllers;
using RoomBookingService.Api.Contracts.Common;
using RoomBookingService.Api.Contracts.Slots;
using RoomBookingService.Api.Domain.Exceptions;
using RoomBookingService.Api.Services.Slots;

namespace RoomBookingService.UnitTests.Controllers;

[Trait("Category", "Unit")]
public sealed class SlotControllerTests
{
    [Fact]
    public async Task GetList_ShouldReturn400_WhenDateIsMissing()
    {
        var slotService = new Mock<ISlotService>();
        var controller = new SlotController(slotService.Object);

        var result = await controller.GetList(Guid.NewGuid(), null);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var error = Assert.IsType<ErrorResponse>(badRequest.Value);

        Assert.Equal("INVALID_REQUEST", error.Error.Code);
    }

    [Fact]
    public async Task GetList_ShouldReturn400_WhenDateIsInvalid()
    {
        var slotService = new Mock<ISlotService>();
        var controller = new SlotController(slotService.Object);

        var result = await controller.GetList(Guid.NewGuid(), "not-a-date");

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var error = Assert.IsType<ErrorResponse>(badRequest.Value);

        Assert.Equal("INVALID_REQUEST", error.Error.Code);
    }

    [Fact]
    public async Task GetList_ShouldReturn200_WhenSlotsFound()
    {
        var roomId = Guid.NewGuid();
        var date = "2026-04-10";

        var slotService = new Mock<ISlotService>();
        slotService
            .Setup(x => x.GetAvailableSlotsAsync(roomId, DateOnly.Parse(date)))
            .ReturnsAsync(new List<SlotResponse>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    RoomId = roomId,
                    Start = new DateTime(2026, 4, 10, 9, 0, 0, DateTimeKind.Utc),
                    End = new DateTime(2026, 4, 10, 9, 30, 0, DateTimeKind.Utc)
                }
            });

        var controller = new SlotController(slotService.Object);

        var result = await controller.GetList(roomId, date);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<SlotsListResponse>(okResult.Value);

        Assert.Single(response.Slots);
        Assert.Equal(roomId, response.Slots[0].RoomId);
    }

    [Fact]
    public async Task GetList_ShouldReturn404_WhenRoomNotFound()
    {
        var roomId = Guid.NewGuid();
        var date = "2026-04-10";

        var slotService = new Mock<ISlotService>();
        slotService
            .Setup(x => x.GetAvailableSlotsAsync(roomId, DateOnly.Parse(date)))
            .ThrowsAsync(new RoomNotFoundException(roomId));

        var controller = new SlotController(slotService.Object);

        var result = await controller.GetList(roomId, date);

        var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
        var error = Assert.IsType<ErrorResponse>(notFound.Value);

        Assert.Equal("ROOM_NOT_FOUND", error.Error.Code);
    }
}
