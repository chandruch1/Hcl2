using Hotelmanagement.api.DTOs;
using Hotelmanagement.api.Model;
using Hotelmanagement.api.Repositories.Interfaces;
using Hotelmanagement.api.Services.Services;
using Moq;
using Xunit;

namespace Hotelmanagement.api.Tests.Services;

public class AuthServiceTests
{
    [Fact]
    public async Task UserExists_ReturnsRepositoryResult()
    {
        // Arrange
        const string email = "user@example.com";
        var repository = new Mock<IAuthRepo>();
        repository.Setup(authRepo => authRepo.UserExistsAsync(email)).ReturnsAsync(true);
        var service = new AuthService(repository.Object);

        // Act
        var result = await service.UserExists(email);

        // Assert
        Assert.True(result);
        repository.Verify(authRepo => authRepo.UserExistsAsync(email), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_ReturnsUserFromRepository()
    {
        // Arrange
        var dto = new UserLoginDto { Email = "user@example.com", PassWord = "secret" };
        var user = new User { Id = 5, Email = dto.Email };
        var repository = new Mock<IAuthRepo>();
        repository.Setup(authRepo => authRepo.LoginAsync(dto)).ReturnsAsync(user);
        var service = new AuthService(repository.Object);

        // Act
        var result = await service.LoginAsync(dto);

        // Assert
        Assert.Same(user, result);
        repository.Verify(authRepo => authRepo.LoginAsync(dto), Times.Once);
    }

    [Fact]
    public async Task CustomerRegisterAsync_CreatesCustomerWithHashedPassword()
    {
        // Arrange
        var dto = new CustomerRegisterdto
        {
            UserName = "Avery",
            Email = "avery@example.com",
            Password = "customer-password"
        };
        User? registeredUser = null;
        var repository = new Mock<IAuthRepo>();
        repository.Setup(authRepo => authRepo.CustomerRegisterAsync(It.IsAny<User>()))
            .Callback<User>(user => registeredUser = user)
            .ReturnsAsync(true);
        var service = new AuthService(repository.Object);

        // Act
        var result = await service.CustomerRegisterAsync(dto);

        // Assert
        Assert.True(result);
        var userSentToRepository = Assert.IsType<User>(registeredUser);
        Assert.Equal(dto.UserName, userSentToRepository.UserName);
        Assert.Equal(dto.Email, userSentToRepository.Email);
        Assert.Equal(Role.Customers, userSentToRepository.Role);
        Assert.True(BCrypt.Net.BCrypt.Verify(dto.Password, userSentToRepository.PasswordHash));
        repository.Verify(authRepo => authRepo.CustomerRegisterAsync(It.IsAny<User>()), Times.Once);
    }
}
