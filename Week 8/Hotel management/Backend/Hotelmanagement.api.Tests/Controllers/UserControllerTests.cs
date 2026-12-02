using Hotelmanagement.api.Controllers;
using Hotelmanagement.api.Model;
using Hotelmanagement.api.Services.Interfaces;
using Moq;
using Xunit;

namespace Hotelmanagement.api.Tests.Controllers;

public class UserControllerTests
{
    [Fact]
    public async Task ListUserAsync_ReturnsUsersFromService()
    {
        // Arrange
        var users = new List<User?>
        {
            new() { Id = 1, UserName = "Avery", Email = "avery@example.com" }
        };
        var service = new Mock<IUserService>();
        service.Setup(userService => userService.ListUserAsync()).ReturnsAsync(users);
        var controller = new UserController(service.Object);

        // Act
        var result = await controller.ListUserAsync();

        // Assert
        Assert.Same(users, result);
        service.Verify(userService => userService.ListUserAsync(), Times.Once);
    }
}
