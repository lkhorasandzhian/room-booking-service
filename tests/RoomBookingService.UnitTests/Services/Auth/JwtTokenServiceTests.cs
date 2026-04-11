using Microsoft.Extensions.Options;
using RoomBookingService.Api.Infrastructure.Auth;
using RoomBookingService.Api.Services.Auth;
using System.IdentityModel.Tokens.Jwt;

namespace RoomBookingService.UnitTests.Services.Auth;

[Trait("Category", "Unit")]
public sealed class JwtTokenServiceTests
{
    private static JwtTokenService CreateService(JwtOptions? options = null)
    {
        var jwtOptions = options ?? new JwtOptions
        {
            Issuer = "RoomBookingService.Testing",
            Audience = "RoomBookingService.Testing",
            SecretKey = "test_secret_key_for_unit_tests_only_12345",
            ExpiresInMinutes = 60
        };

        return new JwtTokenService(Options.Create(jwtOptions));
    }

    [Fact]
    public void GenerateToken_ShouldReturnJwtString()
    {
        var service = CreateService();

        var token = service.GenerateToken(Guid.NewGuid(), "user");

        Assert.False(string.IsNullOrWhiteSpace(token));
    }

    [Fact]
    public void GenerateToken_ShouldContainUserIdClaim()
    {
        var service = CreateService();
        var userId = Guid.NewGuid();

        var token = service.GenerateToken(userId, "user");

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        var claim = jwt.Claims.FirstOrDefault(c => c.Type == "user_id");

        Assert.NotNull(claim);
        Assert.Equal(userId.ToString(), claim!.Value);
    }

    [Fact]
    public void GenerateToken_ShouldContainRoleClaim()
    {
        var service = CreateService();

        var token = service.GenerateToken(Guid.NewGuid(), "admin");

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        var claim = jwt.Claims.FirstOrDefault(c => c.Type == "role");

        Assert.NotNull(claim);
        Assert.Equal("admin", claim!.Value);
    }

    [Fact]
    public void GenerateToken_ShouldUseConfiguredIssuerAndAudience()
    {
        var service = CreateService(new JwtOptions
        {
            Issuer = "CustomIssuer",
            Audience = "CustomAudience",
            SecretKey = "test_secret_key_for_unit_tests_only_12345",
            ExpiresInMinutes = 60
        });

        var token = service.GenerateToken(Guid.NewGuid(), "user");

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.Equal("CustomIssuer", jwt.Issuer);
        Assert.Contains("CustomAudience", jwt.Audiences);
    }

    [Fact]
    public void GenerateToken_ShouldSetExpirationCloseToConfiguredValue()
    {
        var service = CreateService(new JwtOptions
        {
            Issuer = "RoomBookingService.Testing",
            Audience = "RoomBookingService.Testing",
            SecretKey = "test_secret_key_for_unit_tests_only_12345",
            ExpiresInMinutes = 30
        });

        var before = DateTime.UtcNow;

        var token = service.GenerateToken(Guid.NewGuid(), "user");

        var after = DateTime.UtcNow;
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.NotNull(jwt.ValidTo);
        Assert.True(jwt.ValidTo >= before.AddMinutes(30).AddSeconds(-5));
        Assert.True(jwt.ValidTo <= after.AddMinutes(30).AddSeconds(5));
    }
}
