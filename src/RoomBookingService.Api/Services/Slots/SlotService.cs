using Microsoft.EntityFrameworkCore;

using RoomBookingService.Api.Contracts.Slots;
using RoomBookingService.Api.Domain.Exceptions;
using RoomBookingService.Api.Infrastructure.Persistence;

namespace RoomBookingService.Api.Services.Slots;

public sealed class SlotService : ISlotService
{
    private readonly AppDbContext _db;

    public SlotService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<SlotResponse>> GetAvailableSlotsAsync(Guid roomId, DateOnly date)
    {
        var roomExists = await _db.Rooms
            .AsNoTracking()
            .AnyAsync(r => r.Id == roomId);

        if (!roomExists)
        {
            throw new RoomNotFoundException(roomId);
        }

        var hasSchedule = await _db.Schedules
            .AsNoTracking()
            .AnyAsync(s => s.RoomId == roomId);

        if (!hasSchedule)
        {
            return [];
        }

        var dayStart = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var dayEnd = dayStart.AddDays(1);

        var slots = await _db.Slots
            .AsNoTracking()
            .Where(s => s.RoomId == roomId &&
                        s.Start >= dayStart &&
                        s.Start < dayEnd)
            .Where(s => !_db.Bookings.Any(b => b.SlotId == s.Id && b.Status == "active"))
            .OrderBy(s => s.Start)
            .Select(s => new SlotResponse
            {
                Id = s.Id,
                RoomId = s.RoomId,
                Start = s.Start,
                End = s.End
            })
            .ToListAsync();

        return slots;
    }
}
