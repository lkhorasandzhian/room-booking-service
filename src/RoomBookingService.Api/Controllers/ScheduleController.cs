using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBookingService.Api.Contracts.Common;
using RoomBookingService.Api.Contracts.Schedules;
using RoomBookingService.Api.Domain.Exceptions;
using RoomBookingService.Api.Services.Schedules;

namespace RoomBookingService.Api.Controllers;

[ApiController]
[Route("rooms/{roomId:guid}/schedule")]
[Authorize(Roles = "admin")]
public sealed class ScheduleController : ControllerBase
{
    private readonly IScheduleService _scheduleService;

    public ScheduleController(IScheduleService scheduleService)
    {
        _scheduleService = scheduleService;
    }

    [HttpPost("create")]
    [ProducesResponseType(typeof(CreateScheduleResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CreateScheduleResponse>> Create(
        [FromRoute] Guid roomId,
        [FromBody] CreateScheduleRequest request)
    {
        try
        {
            var schedule = await _scheduleService.CreateAsync(roomId, request);

            return StatusCode(StatusCodes.Status201Created, new CreateScheduleResponse
            {
                Schedule = schedule
            });
        }
        catch (InvalidScheduleException ex)
        {
            return BadRequest(ErrorResponse.Create("INVALID_REQUEST", ex.Message));
        }
        catch (RoomNotFoundException)
        {
            return NotFound(ErrorResponse.Create("ROOM_NOT_FOUND", "room not found"));
        }
        catch (ScheduleAlreadyExistsException)
        {
            return Conflict(ErrorResponse.Create("SCHEDULE_EXISTS", "schedule for this room already exists and cannot be changed"));
        }
    }
}
