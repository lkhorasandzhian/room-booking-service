using Microsoft.EntityFrameworkCore;

using RoomBookingService.Api.Contracts.Rooms;
using RoomBookingService.Api.Domain.Entities;
using RoomBookingService.Api.Infrastructure.Persistence;

namespace RoomBookingService.Api.Services.Rooms;

public class RoomService : IRoomService
{
    private readonly AppDbContext _db;

    public RoomService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<RoomResponse>> GetRoomsAsync()
    {
        return await _db.Rooms
            .AsNoTracking()
            .Select(r => new RoomResponse
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                Capacity = r.Capacity,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<RoomResponse> CreateRoomAsync(CreateRoomRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("Name is required");
        }

        var room = new Room
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Capacity = request.Capacity,
            CreatedAt = DateTime.UtcNow
        };

        _db.Rooms.Add(room);
        await _db.SaveChangesAsync();

        return new RoomResponse
        {
            Id = room.Id,
            Name = room.Name,
            Description = room.Description,
            Capacity = room.Capacity,
            CreatedAt = room.CreatedAt
        };
    }
}
