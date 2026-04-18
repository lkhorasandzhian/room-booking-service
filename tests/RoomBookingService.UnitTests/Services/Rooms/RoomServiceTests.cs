using RoomBookingService.Api.Contracts.Rooms;
using RoomBookingService.Api.Services.Rooms;
using RoomBookingService.UnitTests.Services.Common;

namespace RoomBookingService.UnitTests.Services.Rooms;

[Trait("Category", "Unit")]
public sealed class RoomServiceTests
{
    [Fact]
    public async Task GetRoomsAsync_ShouldReturnEmptyList_WhenNoRoomsExist()
    {
        using var db = TestDbContextFactory.Create();
        var service = new RoomService(db);

        var result = await service.GetRoomsAsync();

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetRoomsAsync_ShouldReturnAllRooms()
    {
        using var db = TestDbContextFactory.Create();

        var ct = TestContext.Current.CancellationToken;

        db.Rooms.Add(new Api.Domain.Entities.Room
        {
            Id = Guid.NewGuid(),
            Name = "Room A",
            Description = "First room",
            Capacity = 4,
            CreatedAt = DateTime.UtcNow
        });

        db.Rooms.Add(new Api.Domain.Entities.Room
        {
            Id = Guid.NewGuid(),
            Name = "Room B",
            Description = "Second room",
            Capacity = 8,
            CreatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync(ct);

        var service = new RoomService(db);

        var result = await service.GetRoomsAsync();

        Assert.Equal(2, result.Count);
        Assert.Contains(result, x => x.Name == "Room A");
        Assert.Contains(result, x => x.Name == "Room B");
    }

    [Fact]
    public async Task CreateRoomAsync_ShouldThrow_WhenNameIsEmpty()
    {
        using var db = TestDbContextFactory.Create();
        var service = new RoomService(db);

        var request = new CreateRoomRequest
        {
            Name = "",
            Description = "Test",
            Capacity = 6
        };

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateRoomAsync(request));
    }

    [Fact]
    public async Task CreateRoomAsync_ShouldThrow_WhenNameIsWhitespace()
    {
        using var db = TestDbContextFactory.Create();
        var service = new RoomService(db);

        var request = new CreateRoomRequest
        {
            Name = "   ",
            Description = "Test",
            Capacity = 6
        };

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateRoomAsync(request));
    }

    [Fact]
    public async Task CreateRoomAsync_ShouldCreateRoom_WhenRequestIsValid()
    {
        using var db = TestDbContextFactory.Create();
        var service = new RoomService(db);

        var request = new CreateRoomRequest
        {
            Name = "Conference Room",
            Description = "Large room",
            Capacity = 10
        };

        var result = await service.CreateRoomAsync(request);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Conference Room", result.Name);
        Assert.Equal("Large room", result.Description);
        Assert.Equal(10, result.Capacity);
        Assert.NotNull(result.CreatedAt);

        Assert.Single(db.Rooms);
    }

    [Fact]
    public async Task CreateRoomAsync_ShouldPersistCreatedRoom()
    {
        using var db = TestDbContextFactory.Create();
        var service = new RoomService(db);

        var request = new CreateRoomRequest
        {
            Name = "Persisted Room",
            Description = "Saved to db",
            Capacity = 12
        };

        var created = await service.CreateRoomAsync(request);
        var stored = db.Rooms.Single();

        Assert.Equal(created.Id, stored.Id);
        Assert.Equal("Persisted Room", stored.Name);
        Assert.Equal("Saved to db", stored.Description);
        Assert.Equal(12, stored.Capacity);
    }
}
