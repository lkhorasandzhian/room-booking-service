using System.Security.Claims;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using RoomBookingService.Api.Contracts.Bookings;
using RoomBookingService.Api.Contracts.Common;
using RoomBookingService.Api.Domain.Exceptions;
using RoomBookingService.Api.Services.Bookings;

namespace RoomBookingService.Api.Controllers;

/// <summary>
/// Операции бронирования слотов и просмотра бронирований.
/// </summary>
[ApiController]
[Route("bookings")]
[Authorize]
public sealed class BookingController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    /// <summary>
    /// Создаёт новое бронирование выбранного слота для текущего пользователя.
    /// </summary>
    [HttpPost("create")]
    [Authorize(Roles = "user")]
    [ProducesResponseType(typeof(CreateBookingResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CreateBookingResponse>> Create([FromBody] CreateBookingRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            var booking = await _bookingService.CreateAsync(userId, request);

            return StatusCode(StatusCodes.Status201Created, new CreateBookingResponse
            {
                Booking = booking
            });
        }
        catch (InvalidRequestException ex)
        {
            return BadRequest(ErrorResponse.Create("INVALID_REQUEST", ex.Message));
        }
        catch (SlotNotFoundException)
        {
            return NotFound(ErrorResponse.Create("SLOT_NOT_FOUND", "slot not found"));
        }
        catch (SlotAlreadyBookedException)
        {
            return Conflict(ErrorResponse.Create("SLOT_ALREADY_BOOKED", "slot is already booked"));
        }
    }

    /// <summary>
    /// Возвращает список будущих бронирований текущего пользователя.
    /// </summary>
    [HttpGet("my")]
    [Authorize(Roles = "user")]
    [ProducesResponseType(typeof(MyBookingsResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<MyBookingsResponse>> My()
    {
        var userId = GetCurrentUserId();
        var bookings = await _bookingService.GetMyFutureBookingsAsync(userId);

        return Ok(new MyBookingsResponse { Bookings = bookings });
    }

    /// <summary>
    /// Отменяет бронирование текущего пользователя по идентификатору.
    /// </summary>
    [HttpPost("{bookingId:guid}/cancel")]
    [Authorize(Roles = "user")]
    [ProducesResponseType(typeof(CancelBookingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CancelBookingResponse>> Cancel([FromRoute] Guid bookingId)
    {
        try
        {
            var userId = GetCurrentUserId();
            var booking = await _bookingService.CancelAsync(bookingId, userId);

            return Ok(new CancelBookingResponse { Booking = booking });
        }
        catch (BookingNotFoundException)
        {
            return NotFound(ErrorResponse.Create("BOOKING_NOT_FOUND", "booking not found"));
        }
        catch (ForbiddenBookingActionException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                ErrorResponse.Create("FORBIDDEN", ex.Message));
        }
    }

    /// <summary>
    /// Возвращает постраничный список всех бронирований для администратора.
    /// </summary>
    [HttpGet("list")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(typeof(CancelBookingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookingsListResponse>> List([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
        {
            return BadRequest(ErrorResponse.Create("INVALID_REQUEST", "invalid pagination parameters"));
        }

        var (Bookings, Total) = await _bookingService.GetAllAsync(page, pageSize);

        return Ok(new BookingsListResponse
        {
            Bookings = Bookings,
            Pagination = new PaginationResponse
            {
                Page = page,
                PageSize = pageSize,
                Total = Total
            }
        });
    }

    private Guid GetCurrentUserId()
    {
        var value = User.FindFirstValue("user_id");

        if (!Guid.TryParse(value, out var userId))
        {
            throw new InvalidOperationException("Authenticated user_id claim is missing or invalid.");
        }

        return userId;
    }
}
