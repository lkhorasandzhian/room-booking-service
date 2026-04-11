using Microsoft.AspNetCore.Mvc;
using Moq;
using RoomBookingService.Api.Controllers;
using RoomBookingService.Api.Contracts.Rooms;
using RoomBookingService.Api.Services.Rooms;

namespace RoomBookingService.UnitTests.Controllers;

[Trait("Category", "Unit")]
public sealed class RoomControllerTests
{
    [Fact]
    public async Task GetRooms_ShouldReturnOk_WithRoomsListResponse()
    {
        var roomService = new Mock<IRoomService>();
        roomService
            .Setup(x => x.GetRoomsAsync())
            .ReturnsAsync(new List<RoomResponse>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Room A",
                    Description = "First room",
                    Capacity = 4,
                    CreatedAt = DateTime.UtcNow
                }
            });

        var controller = new RoomsController(roomService.Object);

        var result = await controller.GetRooms();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<RoomsListResponse>(okResult.Value);

        Assert.Single(response.Rooms);
        Assert.Equal("Room A", response.Rooms[0].Name);
    }

    [Fact]
    public async Task GetRooms_ShouldReturnOk_WithEmptyRoomsList()
    {
        var roomService = new Mock<IRoomService>();
        roomService
            .Setup(x => x.GetRoomsAsync())
            .ReturnsAsync(new List<RoomResponse>());

        var controller = new RoomsController(roomService.Object);

        var result = await controller.GetRooms();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<RoomsListResponse>(okResult.Value);

        Assert.Empty(response.Rooms);
    }

    [Fact]
    public async Task CreateRoom_ShouldReturnStatus201_WithCreateRoomResponse()
    {
        var createdRoom = new RoomResponse
        {
            Id = Guid.NewGuid(),
            Name = "Created room",
            Description = "New room",
            Capacity = 10,
            CreatedAt = DateTime.UtcNow
        };

        var roomService = new Mock<IRoomService>();
        roomService
            .Setup(x => x.CreateRoomAsync(It.IsAny<CreateRoomRequest>()))
            .ReturnsAsync(createdRoom);

        var controller = new RoomsController(roomService.Object);

        var request = new CreateRoomRequest
        {
            Name = "Created room",
            Description = "New room",
            Capacity = 10
        };

        var result = await controller.CreateRoom(request);

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(201, objectResult.StatusCode);

        var response = Assert.IsType<CreateRoomResponse>(objectResult.Value);
        Assert.Equal(createdRoom.Id, response.Room.Id);
        Assert.Equal("Created room", response.Room.Name);
    }
}
