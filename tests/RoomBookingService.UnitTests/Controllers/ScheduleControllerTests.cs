using Microsoft.AspNetCore.Mvc;

using Moq;

using RoomBookingService.Api.Contracts.Common;
using RoomBookingService.Api.Contracts.Schedules;
using RoomBookingService.Api.Controllers;
using RoomBookingService.Api.Domain.Exceptions;
using RoomBookingService.Api.Services.Schedules;

namespace RoomBookingService.UnitTests.Controllers;

[Trait("Category", "Unit")]
public sealed class ScheduleControllerTests
{
    [Fact]
    public async Task Create_ShouldReturn201_WhenScheduleCreated()
    {
        var roomId = Guid.NewGuid();

        var scheduleService = new Mock<IScheduleService>();
        scheduleService
            .Setup(x => x.CreateAsync(roomId, It.IsAny<CreateScheduleRequest>()))
            .ReturnsAsync(new ScheduleResponse
            {
                Id = Guid.NewGuid(),
                RoomId = roomId,
                DaysOfWeek = [1, 2],
                StartTime = "09:00",
                EndTime = "10:00"
            });

        var controller = new ScheduleController(scheduleService.Object);

        var result = await controller.Create(roomId, new CreateScheduleRequest
        {
            DaysOfWeek = [1, 2],
            StartTime = "09:00",
            EndTime = "10:00"
        });

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(201, objectResult.StatusCode);

        var response = Assert.IsType<CreateScheduleResponse>(objectResult.Value);
        Assert.Equal(roomId, response.Schedule.RoomId);
    }

    [Fact]
    public async Task Create_ShouldReturn400_WhenScheduleIsInvalid()
    {
        var roomId = Guid.NewGuid();

        var scheduleService = new Mock<IScheduleService>();
        scheduleService
            .Setup(x => x.CreateAsync(roomId, It.IsAny<CreateScheduleRequest>()))
            .ThrowsAsync(new InvalidScheduleException("invalid schedule"));

        var controller = new ScheduleController(scheduleService.Object);

        var result = await controller.Create(roomId, new CreateScheduleRequest());

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var error = Assert.IsType<ErrorResponse>(badRequest.Value);

        Assert.Equal("INVALID_REQUEST", error.Error.Code);
    }

    [Fact]
    public async Task Create_ShouldReturn404_WhenRoomNotFound()
    {
        var roomId = Guid.NewGuid();

        var scheduleService = new Mock<IScheduleService>();
        scheduleService
            .Setup(x => x.CreateAsync(roomId, It.IsAny<CreateScheduleRequest>()))
            .ThrowsAsync(new RoomNotFoundException(roomId));

        var controller = new ScheduleController(scheduleService.Object);

        var result = await controller.Create(roomId, new CreateScheduleRequest());

        var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
        var error = Assert.IsType<ErrorResponse>(notFound.Value);

        Assert.Equal("ROOM_NOT_FOUND", error.Error.Code);
    }

    [Fact]
    public async Task Create_ShouldReturn409_WhenScheduleAlreadyExists()
    {
        var roomId = Guid.NewGuid();

        var scheduleService = new Mock<IScheduleService>();
        scheduleService
            .Setup(x => x.CreateAsync(roomId, It.IsAny<CreateScheduleRequest>()))
            .ThrowsAsync(new ScheduleAlreadyExistsException(roomId));

        var controller = new ScheduleController(scheduleService.Object);

        var result = await controller.Create(roomId, new CreateScheduleRequest());

        var conflict = Assert.IsType<ConflictObjectResult>(result.Result);
        var error = Assert.IsType<ErrorResponse>(conflict.Value);

        Assert.Equal("SCHEDULE_EXISTS", error.Error.Code);
    }
}
