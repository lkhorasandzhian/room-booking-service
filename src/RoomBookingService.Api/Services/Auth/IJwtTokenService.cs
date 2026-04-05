namespace RoomBookingService.Api.Services.Auth;

public interface IJwtTokenService
{
    string GenerateToken(Guid userId, string role);
}
