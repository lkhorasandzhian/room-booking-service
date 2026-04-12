using Microsoft.EntityFrameworkCore;

using RoomBookingService.Api.Contracts.Bookings;
using RoomBookingService.Api.Domain.Constants;
using RoomBookingService.Api.Domain.Entities;
using RoomBookingService.Api.Domain.Exceptions;
using RoomBookingService.Api.Infrastructure.Persistence;
using RoomBookingService.Conference.Abstractions;
using RoomBookingService.Conference.Errors;
using RoomBookingService.Conference.Models;

namespace RoomBookingService.Api.Services.Bookings;

public sealed class BookingService : IBookingService
{
    private readonly AppDbContext _db;
    private readonly IConferenceLinkService _conferenceLinkService;

    public BookingService(AppDbContext db, IConferenceLinkService conferenceLinkService)
    {
        _db = db;
        _conferenceLinkService = conferenceLinkService;
    }

    public async Task<BookingResponse> CreateAsync(Guid userId, CreateBookingRequest request)
    {
        if (request is null)
        {
            throw new InvalidRequestException("Request is required.");
        }

        if (request.SlotId == Guid.Empty)
        {
            throw new InvalidRequestException("slotId is required.");
        }

        var slot = await _db.Slots
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.SlotId)
            ?? throw new SlotNotFoundException(request.SlotId);

        if (slot.Start < DateTime.UtcNow)
        {
            throw new InvalidRequestException("cannot create booking for a past slot");
        }

        var alreadyBooked = await _db.Bookings
            .AnyAsync(b => b.SlotId == request.SlotId && b.Status == BookingStatuses.Active);

        if (alreadyBooked)
        {
            throw new SlotAlreadyBookedException(request.SlotId);
        }

        var room = await _db.Rooms
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == slot.RoomId)
            ?? throw new RoomNotFoundException(slot.RoomId);

        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            SlotId = slot.Id,
            UserId = userId,
            Status = BookingStatuses.Active,
            CreatedAt = DateTime.UtcNow,
            ConferenceLink = null
        };

        if (request.CreateConferenceLink)
        {
            try
            {
                var result = await _conferenceLinkService.CreateLinkAsync(
                    new ConferenceLinkRequest(
                        booking.Id,
                        slot.Id,
                        userId,
                        slot.Start,
                        slot.End,
                        room.Name));

                booking.ConferenceLink = result.Url;
            }
            catch (ConferenceServiceUnavailableException)
            {
                booking.ConferenceLink = null;
            }
        }

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();

        return Map(booking);
    }

    public async Task<List<BookingResponse>> GetMyFutureBookingsAsync(Guid userId)
    {
        var now = DateTime.UtcNow;

        var bookings = await _db.Bookings
            .AsNoTracking()
            .Where(b => b.UserId == userId && b.Status == BookingStatuses.Active)
            .Join(
                _db.Slots.AsNoTracking(),
                booking => booking.SlotId,
                slot => slot.Id,
                (booking, slot) => new { booking, slot })
            .Where(x => x.slot.Start >= now)
            .OrderBy(x => x.slot.Start)
            .Select(x => new BookingResponse
            {
                Id = x.booking.Id,
                SlotId = x.booking.SlotId,
                UserId = x.booking.UserId,
                Status = x.booking.Status,
                ConferenceLink = x.booking.ConferenceLink,
                CreatedAt = x.booking.CreatedAt
            })
            .ToListAsync();

        return bookings;
    }

    public async Task<BookingResponse> CancelAsync(Guid bookingId, Guid userId)
    {
        var booking = await _db.Bookings
            .FirstOrDefaultAsync(b => b.Id == bookingId)
            ?? throw new BookingNotFoundException(bookingId);

        if (booking.UserId != userId)
        {
            throw new ForbiddenBookingActionException("cannot cancel another user's booking");
        }

        if (booking.Status == BookingStatuses.Cancelled)
        {
            return Map(booking);
        }

        booking.Status = BookingStatuses.Cancelled;
        await _db.SaveChangesAsync();

        return Map(booking);
    }

    public async Task<(List<BookingResponse> Bookings, int Total)> GetAllAsync(int page, int pageSize)
    {
        var query = _db.Bookings
            .AsNoTracking()
            .OrderByDescending(b => b.CreatedAt);

        var total = await query.CountAsync();

        var bookings = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new BookingResponse
            {
                Id = b.Id,
                SlotId = b.SlotId,
                UserId = b.UserId,
                Status = b.Status,
                ConferenceLink = b.ConferenceLink,
                CreatedAt = b.CreatedAt
            })
            .ToListAsync();

        return (bookings, total);
    }

    private static BookingResponse Map(Booking booking)
    {
        return new BookingResponse
        {
            Id = booking.Id,
            SlotId = booking.SlotId,
            UserId = booking.UserId,
            Status = booking.Status,
            ConferenceLink = booking.ConferenceLink,
            CreatedAt = booking.CreatedAt
        };
    }
}
