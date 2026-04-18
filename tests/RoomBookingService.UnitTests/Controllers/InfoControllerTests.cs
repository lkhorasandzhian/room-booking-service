using Microsoft.AspNetCore.Mvc;

using RoomBookingService.Api.Controllers;

namespace RoomBookingService.UnitTests.Controllers;

[Trait("Category", "Unit")]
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
