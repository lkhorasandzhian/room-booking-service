using Microsoft.AspNetCore.Mvc;
using RoomBookingService.Api.Controllers;

namespace RoomBookingService.UnitTests.Controllers;

public sealed class InfoControllerTests
{
    [Fact]
    public void Get_ShouldReturnOkObjectResult()
    {
        var controller = new InfoController();

        var result = controller.Get();

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
    }
}
