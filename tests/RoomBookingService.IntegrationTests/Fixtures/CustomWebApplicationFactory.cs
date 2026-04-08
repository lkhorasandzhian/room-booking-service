using RoomBookingService.IntegrationTests.Common;

namespace RoomBookingService.IntegrationTests.Fixtures;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly PostgreSqlContainer _postgres;

    public CustomWebApplicationFactory(PostgreSqlContainer postgres)
    {
        _postgres = postgres;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        Environment.SetEnvironmentVariable("Jwt__SecretKey", "room_booking_super_secret_key_2026_very_safe_test_123");
        Environment.SetEnvironmentVariable("Jwt__Issuer", "RoomBookingService");
        Environment.SetEnvironmentVariable("Jwt__Audience", "RoomBookingServiceUsers");
        Environment.SetEnvironmentVariable("Jwt__ExpiresInMinutes", "60");

        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, configBuilder) =>
        {
            var config = new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = _postgres.GetConnectionString(),
                ["Jwt:SecretKey"] = TestJwt.SecretKey,
                ["Jwt:Issuer"] = TestJwt.Issuer,
                ["Jwt:Audience"] = TestJwt.Audience,
                ["Jwt:ExpiresInMinutes"] = TestJwt.ExpiresInMinutes
            };

            configBuilder.AddInMemoryCollection(config);
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<AppDbContext>();

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseNpgsql(_postgres.GetConnectionString());
            });
        });
    }
}
