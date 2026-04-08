namespace RoomBookingService.IntegrationTests.Fixtures;

public sealed class PostgresContainerFixture : IAsyncLifetime
{
    public PostgreSqlContainer Container { get; private set; } = default!;

    public async ValueTask InitializeAsync()
    {
        Container = new PostgreSqlBuilder("postgres:16")
            .WithDatabase("room_booking_test_db")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .Build();

        await Container.StartAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await Container.DisposeAsync();
    }
}
