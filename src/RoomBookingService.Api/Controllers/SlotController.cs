using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using RoomBookingService.Api.Contracts.Common;
using RoomBookingService.Api.Contracts.Slots;
using RoomBookingService.Api.Domain.Exceptions;
using RoomBookingService.Api.Services.Slots;

namespace RoomBookingService.Api.Controllers;

/// <summary>
/// Операции получения доступных временных слотов комнаты.
/// </summary>
[ApiController]
[Route("rooms/{roomId:guid}/slots")]
[Authorize]
public sealed class SlotController : ControllerBase
{
    private readonly ISlotService _slotService;

    public SlotController(ISlotService slotService)
    {
        _slotService = slotService;
    }

    /// <summary>
    /// Возвращает список доступных слотов комнаты на указанную дату.
    /// </summary>
    [HttpGet("list")]
    [ProducesResponseType(typeof(SlotsListResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SlotsListResponse>> GetList(
        [FromRoute] Guid roomId,
        [FromQuery] string? date)
    {
        if (string.IsNullOrWhiteSpace(date))
        {
            return BadRequest(ErrorResponse.Create("INVALID_REQUEST", "date is required"));
        }

        if (!DateOnly.TryParse(date, out var parsedDate))
        {
            return BadRequest(ErrorResponse.Create("INVALID_REQUEST", "invalid date"));
        }

        try
        {
            var slots = await _slotService.GetAvailableSlotsAsync(roomId, parsedDate);

            return Ok(new SlotsListResponse
            {
                Slots = slots
            });
        }
        catch (RoomNotFoundException)
        {
            return NotFound(ErrorResponse.Create("ROOM_NOT_FOUND", "room not found"));
        }
    }
}
