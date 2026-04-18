using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using RoomBookingService.Api.Contracts.Auth;
using RoomBookingService.Api.Contracts.Common;
using RoomBookingService.Api.Domain.Constants;
using RoomBookingService.Api.Services.Auth;

namespace RoomBookingService.Api.Controllers;

/// <summary>
/// Операции аутентификации и получения тестового JWT-токена.
/// </summary>
[ApiController]
[Route("")]
public sealed class AuthController : ControllerBase
{
    private readonly IJwtTokenService _jwtTokenService;

    public AuthController(IJwtTokenService jwtTokenService)
    {
        _jwtTokenService = jwtTokenService;
    }

    /// <summary>
    /// Выдаёт тестовый JWT-токен для выбранной роли пользователя.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("dummyLogin")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public ActionResult<TokenResponse> DummyLogin([FromBody] DummyLoginRequest request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Role))
        {
            return BadRequest(ErrorResponse.Create("INVALID_REQUEST", "role is required"));
        }

        var role = request.Role.Trim().ToLowerInvariant();

        if (!Roles.IsValid(role))
        {
            return BadRequest(ErrorResponse.Create("INVALID_REQUEST", "invalid role"));
        }

        var userId = role == Roles.Admin ? SystemUsers.AdminId : SystemUsers.UserId;

        var token = _jwtTokenService.GenerateToken(userId, role);

        return Ok(new TokenResponse { Token = token });
    }
}
