using Microsoft.EntityFrameworkCore;

using RoomBookingService.Api.Infrastructure.Persistence;

namespace RoomBookingService.UnitTests.Services.Common;

public static class TestDbContextFactory
{
    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }
}
