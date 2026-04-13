using Microsoft.AspNetCore.Mvc;

namespace RoomBookingService.Api.Controllers;

/// <summary>
/// Служебная информация о состоянии API.
/// </summary>
[ApiController]
[Route("/_info")]
public class InfoController : ControllerBase
{
    /// <summary>
    /// Возвращает признак доступности API.
    /// </summary>
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "ok" });
}
