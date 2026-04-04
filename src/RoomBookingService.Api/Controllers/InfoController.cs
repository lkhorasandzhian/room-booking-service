using Microsoft.AspNetCore.Mvc;

namespace RoomBookingService.Api.Controllers;

[ApiController]
[Route("/_info")]
public class InfoController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new {status = "ok"});
}
