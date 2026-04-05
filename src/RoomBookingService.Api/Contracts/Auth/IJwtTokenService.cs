namespace RoomBookingService.Api.Contracts.Auth;

public interface IJwtTokenService
{
    string GenerateToken(Guid userId, string role);
}
