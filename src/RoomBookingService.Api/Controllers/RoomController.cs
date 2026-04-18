using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using RoomBookingService.Api.Contracts.Rooms;
using RoomBookingService.Api.Services.Rooms;

namespace RoomBookingService.Api.Controllers;

/// <summary>
/// Операции управления переговорными комнатами.
/// </summary>
[ApiController]
[Route("rooms")]
[Authorize]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;

    public RoomsController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    /// <summary>
    /// Возвращает список всех доступных переговорных комнат.
    /// </summary>
    [HttpGet("list")]
    public async Task<ActionResult<RoomsListResponse>> GetRooms()
    {
        var rooms = await _roomService.GetRoomsAsync();

        return Ok(new RoomsListResponse
        {
            Rooms = rooms
        });
    }

    /// <summary>
    /// Создаёт новую переговорную комнату.
    /// </summary>
    [HttpPost("create")]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<CreateRoomResponse>> CreateRoom(
        [FromBody] CreateRoomRequest request)
    {
        var room = await _roomService.CreateRoomAsync(request);

        return StatusCode(201, new CreateRoomResponse
        {
            Room = room
        });
    }
}
