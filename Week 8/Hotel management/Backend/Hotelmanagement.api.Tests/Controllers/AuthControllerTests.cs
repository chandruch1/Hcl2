using Hotelmanagement.api.Controllers;
using Hotelmanagement.api.DTOs;
using Hotelmanagement.api.Model;
using Hotelmanagement.api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Hotelmanagement.api.Tests.Controllers;

public class AuthControllerTests
{
    [Fact]
    public async Task UserLogin_ReturnsConflictWhenUserDoesNotExist()
    {
        // Arrange
        var service = new Mock<IAuthService>();
        service.Setup(auth => auth.UserExists("new@example.com")).ReturnsAsync(false);
        var jwtService = new Mock<IJwtService>();
        var controller = new AuthController(service.Object, jwtService.Object);

        // Act
        var result = await controller.UserLogin(new UserLoginDto { Email = "new@example.com" });

        // Assert
        Assert.IsType<ConflictObjectResult>(result);
        service.Verify(auth => auth.UserExists("new@example.com"), Times.Once);
        service.Verify(auth => auth.LoginAsync(It.IsAny<UserLoginDto>()), Times.Never);
        jwtService.Verify(jwt => jwt.GenerateToken(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task UserLogin_ReturnsUnauthorizedWhenCredentialsAreInvalid()
    {
        // Arrange
        var dto = new UserLoginDto { Email = "user@example.com", PassWord = "wrong" };
        var service = new Mock<IAuthService>();
        service.Setup(auth => auth.UserExists(dto.Email)).ReturnsAsync(true);
        service.Setup(auth => auth.LoginAsync(dto)).ReturnsAsync((User?)null);
        var jwtService = new Mock<IJwtService>();
        var controller = new AuthController(service.Object, jwtService.Object);

        // Act
        var result = await controller.UserLogin(dto);

        // Assert
        var response = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal("Invalid email or password", response.Value);
        jwtService.Verify(jwt => jwt.GenerateToken(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task UserLogin_ReturnsTokenAndRoleWhenCredentialsAreValid()
    {
        // Arrange
        var dto = new UserLoginDto { Email = "admin@example.com", PassWord = "correct" };
        var user = new User { Id = 7, Email = dto.Email, Role = Role.Admin };
        var service = new Mock<IAuthService>();
        service.Setup(auth => auth.UserExists(dto.Email)).ReturnsAsync(true);
        service.Setup(auth => auth.LoginAsync(dto)).ReturnsAsync(user);
        var jwtService = new Mock<IJwtService>();
        jwtService.Setup(jwt => jwt.GenerateToken(user)).Returns("test-token");
        var controller = new AuthController(service.Object, jwtService.Object);

        // Act
        var result = await controller.UserLogin(dto);

        // Assert
        var response = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("test-token", response.Value!.GetType().GetProperty("Token")!.GetValue(response.Value));
        Assert.Equal("Admin", response.Value.GetType().GetProperty("Role")!.GetValue(response.Value));
        jwtService.Verify(jwt => jwt.GenerateToken(user), Times.Once);
    }

    [Fact]
    public async Task CustomerRegister_ReturnsConflictWhenEmailAlreadyExists()
    {
        // Arrange
        var dto = new CustomerRegisterdto { Email = "existing@example.com" };
        var service = new Mock<IAuthService>();
        service.Setup(auth => auth.UserExists(dto.Email)).ReturnsAsync(true);
        var controller = new AuthController(service.Object, Mock.Of<IJwtService>());

        // Act
        var result = await controller.CustomerRegister(dto);

        // Assert
        Assert.IsType<ConflictObjectResult>(result);
        service.Verify(auth => auth.CustomerRegisterAsync(dto), Times.Never);
    }

    [Fact]
    public async Task CustomerRegister_ReturnsConflictWhenRegistrationFails()
    {
        // Arrange
        var dto = new CustomerRegisterdto { Email = "customer@example.com" };
        var service = new Mock<IAuthService>();
        service.Setup(auth => auth.UserExists(dto.Email)).ReturnsAsync(false);
        service.Setup(auth => auth.CustomerRegisterAsync(dto)).ReturnsAsync(false);
        var controller = new AuthController(service.Object, Mock.Of<IJwtService>());

        // Act
        var result = await controller.CustomerRegister(dto);

        // Assert
        Assert.IsType<ConflictObjectResult>(result);
        service.Verify(auth => auth.CustomerRegisterAsync(dto), Times.Once);
    }

    [Fact]
    public async Task CustomerRegister_ReturnsSuccessWhenRegistrationCompletes()
    {
        // Arrange
        var dto = new CustomerRegisterdto { Email = "customer@example.com" };
        var service = new Mock<IAuthService>();
        service.Setup(auth => auth.UserExists(dto.Email)).ReturnsAsync(false);
        service.Setup(auth => auth.CustomerRegisterAsync(dto)).ReturnsAsync(true);
        var controller = new AuthController(service.Object, Mock.Of<IJwtService>());

        // Act
        var result = await controller.CustomerRegister(dto);

        // Assert
        Assert.IsType<OkObjectResult>(result);
        service.Verify(auth => auth.CustomerRegisterAsync(dto), Times.Once);
    }
}
