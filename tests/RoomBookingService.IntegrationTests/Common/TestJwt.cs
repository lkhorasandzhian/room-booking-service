namespace RoomBookingService.IntegrationTests.Common;

public static class TestJwt
{
    public const string SecretKey = "test_secret_key_for_integration_tests_only_12345";
    public const string Issuer = "RoomBookingService.Testing";
    public const string Audience = "RoomBookingService.Testing";
    public const string ExpiresInMinutes = "60";
}
