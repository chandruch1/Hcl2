using Hotelmanagement.api.Model;
using Hotelmanagement.api.Repositories.Interfaces;
using Hotelmanagement.api.Services.Services;
using Moq;
using Xunit;

namespace Hotelmanagement.api.Tests.Services;

public class UserServiceTests
{
    [Fact]
    public async Task ListUserAsync_ReturnsUsersFromRepository()
    {
        // Arrange
        var users = new List<User?>
        {
            new() { Id = 1, UserName = "Avery", Email = "avery@example.com" },
            new() { Id = 2, UserName = "Jordan", Email = "jordan@example.com" }
        };
        var repository = new Mock<IUserRepo>();
        repository.Setup(repo => repo.ListUserAsync()).ReturnsAsync(users);
        var service = new UserService(repository.Object);

        // Act
        var result = await service.ListUserAsync();

        // Assert
        Assert.Equal(users, result);
        repository.Verify(repo => repo.ListUserAsync(), Times.Once);
    }
}
