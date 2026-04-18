using System.Globalization;

using Microsoft.EntityFrameworkCore;

using RoomBookingService.Api.Contracts.Schedules;
using RoomBookingService.Api.Domain.Entities;
using RoomBookingService.Api.Domain.Exceptions;
using RoomBookingService.Api.Infrastructure.Persistence;

namespace RoomBookingService.Api.Services.Schedules;

public sealed class ScheduleService : IScheduleService
{
    private const int _slotDurationMinutes = 30;

    /// <summary>
    /// Includes today and the next 7 days.
    /// </summary>
    private const int _generationWindowDays = 8;

    private readonly AppDbContext _db;

    public ScheduleService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ScheduleResponse> CreateAsync(Guid roomId, CreateScheduleRequest request)
    {
        ValidateRequest(request);

        var roomExists = await _db.Rooms.AnyAsync(r => r.Id == roomId);
        if (!roomExists)
        {
            throw new RoomNotFoundException(roomId);
        }

        var scheduleExists = await _db.Schedules.AnyAsync(s => s.RoomId == roomId);
        if (scheduleExists)
        {
            throw new ScheduleAlreadyExistsException(roomId);
        }

        var normalizedDays = request.DaysOfWeek
            .Distinct()
            .OrderBy(x => x)
            .ToList();

        var startTime = ParseTime(request.StartTime);
        var endTime = ParseTime(request.EndTime);

        if (startTime >= endTime)
        {
            throw new InvalidScheduleException("startTime must be earlier than endTime.");
        }

        var duration = endTime - startTime;
        if (duration.TotalMinutes < _slotDurationMinutes)
        {
            throw new InvalidScheduleException("Time range must be at least 30 minutes.");
        }

        var schedule = new Schedule
        {
            Id = Guid.NewGuid(),
            RoomId = roomId,
            DaysOfWeek = normalizedDays,
            StartTime = startTime,
            EndTime = endTime
        };

        var slots = GenerateSlots(
            roomId,
            normalizedDays,
            startTime,
            endTime,
            DateTime.UtcNow.Date,
            _generationWindowDays);

        _db.Schedules.Add(schedule);
        _db.Slots.AddRange(slots);

        await _db.SaveChangesAsync();

        return new ScheduleResponse
        {
            Id = schedule.Id,
            RoomId = schedule.RoomId,
            DaysOfWeek = normalizedDays,
            StartTime = schedule.StartTime.ToString(@"hh\:mm"),
            EndTime = schedule.EndTime.ToString(@"hh\:mm")
        };
    }

    private static void ValidateRequest(CreateScheduleRequest? request)
    {
        if (request is null)
        {
            throw new InvalidScheduleException("Request is required.");
        }

        if (request.DaysOfWeek is null || request.DaysOfWeek.Count == 0)
        {
            throw new InvalidScheduleException("daysOfWeek is required.");
        }

        if (request.DaysOfWeek.Any(d => d < 1 || d > 7))
        {
            throw new InvalidScheduleException("daysOfWeek must contain values from 1 to 7.");
        }

        if (string.IsNullOrWhiteSpace(request.StartTime))
        {
            throw new InvalidScheduleException("startTime is required.");
        }

        if (string.IsNullOrWhiteSpace(request.EndTime))
        {
            throw new InvalidScheduleException("endTime is required.");
        }
    }

    private static TimeSpan ParseTime(string value)
    {
        var formats = new[] { @"hh\:mm", @"h\:mm" };

        if (!TimeSpan.TryParseExact(value, formats, CultureInfo.InvariantCulture, out var result))
        {
            throw new InvalidScheduleException("Time must be in HH:mm format.");
        }

        return result;
    }

    private static List<Slot> GenerateSlots(
        Guid roomId,
        IReadOnlyCollection<int> daysOfWeek,
        TimeSpan startTime,
        TimeSpan endTime,
        DateTime startDateUtc,
        int daysToGenerate)
    {
        var slots = new List<Slot>();

        for (var i = 0; i < daysToGenerate; i++)
        {
            var date = startDateUtc.AddDays(i);

            var isoDay = ToIsoDayOfWeek(date.DayOfWeek);
            if (!daysOfWeek.Contains(isoDay))
            {
                continue;
            }

            var currentStart = date.Add(startTime);
            var lastEndBoundary = date.Add(endTime);

            while (currentStart.AddMinutes(_slotDurationMinutes) <= lastEndBoundary)
            {
                var currentEnd = currentStart.AddMinutes(_slotDurationMinutes);

                slots.Add(new Slot
                {
                    Id = Guid.NewGuid(),
                    RoomId = roomId,
                    Start = DateTime.SpecifyKind(currentStart, DateTimeKind.Utc),
                    End = DateTime.SpecifyKind(currentEnd, DateTimeKind.Utc)
                });

                currentStart = currentEnd;
            }
        }

        return slots;
    }

    private static int ToIsoDayOfWeek(DayOfWeek dayOfWeek)
    {
        return dayOfWeek switch
        {
            DayOfWeek.Monday => 1,
            DayOfWeek.Tuesday => 2,
            DayOfWeek.Wednesday => 3,
            DayOfWeek.Thursday => 4,
            DayOfWeek.Friday => 5,
            DayOfWeek.Saturday => 6,
            DayOfWeek.Sunday => 7,
            _ => throw new ArgumentOutOfRangeException(nameof(dayOfWeek))
        };
    }
}
