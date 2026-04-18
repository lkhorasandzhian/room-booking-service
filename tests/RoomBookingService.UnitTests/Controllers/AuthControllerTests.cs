using Microsoft.AspNetCore.Mvc;

using Moq;

using RoomBookingService.Api.Contracts.Auth;
using RoomBookingService.Api.Contracts.Common;
using RoomBookingService.Api.Controllers;
using RoomBookingService.Api.Domain.Constants;
using RoomBookingService.Api.Services.Auth;

namespace RoomBookingService.UnitTests.Controllers;

[Trait("Category", "Unit")]
public sealed class AuthControllerTests
{
    [Fact]
    public void DummyLogin_ShouldReturnBadRequest_WhenRequestIsNull()
    {
        var jwt = new Mock<IJwtTokenService>();
        var controller = new AuthController(jwt.Object);

        var result = controller.DummyLogin(null!);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var error = Assert.IsType<ErrorResponse>(badRequest.Value);

        Assert.Equal("INVALID_REQUEST", error.Error.Code);
    }

    [Fact]
    public void DummyLogin_ShouldReturnBadRequest_WhenRoleIsEmpty()
    {
        var jwt = new Mock<IJwtTokenService>();
        var controller = new AuthController(jwt.Object);

        var result = controller.DummyLogin(new DummyLoginRequest
        {
            Role = ""
        });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var error = Assert.IsType<ErrorResponse>(badRequest.Value);

        Assert.Equal("INVALID_REQUEST", error.Error.Code);
    }

    [Fact]
    public void DummyLogin_ShouldReturnBadRequest_WhenRoleIsInvalid()
    {
        var jwt = new Mock<IJwtTokenService>();
        var controller = new AuthController(jwt.Object);

        var result = controller.DummyLogin(new DummyLoginRequest
        {
            Role = "manager"
        });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var error = Assert.IsType<ErrorResponse>(badRequest.Value);

        Assert.Equal("INVALID_REQUEST", error.Error.Code);
    }

    [Fact]
    public void DummyLogin_ShouldReturnToken_WhenRoleIsAdmin()
    {
        var jwt = new Mock<IJwtTokenService>();
        jwt.Setup(x => x.GenerateToken(SystemUsers.AdminId, Roles.Admin))
            .Returns("admin_token");

        var controller = new AuthController(jwt.Object);

        var result = controller.DummyLogin(new DummyLoginRequest
        {
            Role = "admin"
        });

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<TokenResponse>(okResult.Value);

        Assert.Equal("admin_token", response.Token);
    }

    [Fact]
    public void DummyLogin_ShouldTrimAndNormalizeRole()
    {
        var jwt = new Mock<IJwtTokenService>();
        jwt.Setup(x => x.GenerateToken(SystemUsers.UserId, Roles.User))
            .Returns("user_token");

        var controller = new AuthController(jwt.Object);

        var result = controller.DummyLogin(new DummyLoginRequest
        {
            Role = "  UsEr  "
        });

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<TokenResponse>(okResult.Value);

        Assert.Equal("user_token", response.Token);
    }
}
