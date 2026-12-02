using Hotelmanagement.api.DTOs;
using Hotelmanagement.api.Model;
using Hotelmanagement.api.Repositories.Interfaces;
using Hotelmanagement.api.Services.Services;
using Moq;
using Xunit;

namespace Hotelmanagement.api.Tests.Services;

public class HotelServiceTests
{
    [Fact]
    public async Task GetHotelAsync_ReturnsHotelsFromRepository()
    {
        // Arrange
        var hotels = new List<Hotel> { new() { HotelId = 1, HotelName = "Harbor Hotel" } };
        var repository = new Mock<IHotelRepo>();
        repository.Setup(hotelRepo => hotelRepo.GetHotelAsync()).ReturnsAsync(hotels);
        var service = new HotelService(repository.Object);

        // Act
        var result = await service.GetHotelAsync();

        // Assert
        Assert.Same(hotels, result);
        repository.Verify(hotelRepo => hotelRepo.GetHotelAsync(), Times.Once);
    }

    [Fact]
    public async Task IsExsist_ReturnsRepositoryResult()
    {
        // Arrange
        const string email = "hotel@example.com";
        var repository = new Mock<IHotelRepo>();
        repository.Setup(hotelRepo => hotelRepo.IsExsist(email)).ReturnsAsync(true);
        var service = new HotelService(repository.Object);

        // Act
        var result = await service.IsExsist(email);

        // Assert
        Assert.True(result);
        repository.Verify(hotelRepo => hotelRepo.IsExsist(email), Times.Once);
    }

    [Fact]
    public async Task AddHotelAsync_ReturnsHotelFromRepository()
    {
        // Arrange
        var hotel = new Hotel { HotelId = 2, HotelName = "Harbor Hotel" };
        var repository = new Mock<IHotelRepo>();
        repository.Setup(hotelRepo => hotelRepo.AddHotelAsync(hotel)).ReturnsAsync(hotel);
        var service = new HotelService(repository.Object);

        // Act
        var result = await service.AddHotelAsync(hotel);

        // Assert
        Assert.Same(hotel, result);
        repository.Verify(hotelRepo => hotelRepo.AddHotelAsync(hotel), Times.Once);
    }

    [Fact]
    public async Task GetHotelById_ReturnsHotelFromRepository()
    {
        // Arrange
        const int hotelId = 8;
        var hotel = new Hotel { HotelId = hotelId };
        var repository = new Mock<IHotelRepo>();
        repository.Setup(hotelRepo => hotelRepo.GetHotelById(hotelId)).ReturnsAsync(hotel);
        var service = new HotelService(repository.Object);

        // Act
        var result = await service.GetHotelById(hotelId);

        // Assert
        Assert.Same(hotel, result);
        repository.Verify(hotelRepo => hotelRepo.GetHotelById(hotelId), Times.Once);
    }

    [Fact]
    public async Task UpdateHotelAsync_ReturnsUpdatedHotelFromRepository()
    {
        // Arrange
        const int hotelId = 3;
        var dto = new UpdateHoteldto { HotelName = "Updated Hotel" };
        var hotel = new Hotel { HotelId = hotelId, HotelName = dto.HotelName };
        var repository = new Mock<IHotelRepo>();
        repository.Setup(hotelRepo => hotelRepo.UpdateHotelAsync(hotelId, dto)).ReturnsAsync(hotel);
        var service = new HotelService(repository.Object);

        // Act
        var result = await service.UpdateHotelAsync(hotelId, dto);

        // Assert
        Assert.Same(hotel, result);
        repository.Verify(hotelRepo => hotelRepo.UpdateHotelAsync(hotelId, dto), Times.Once);
    }

    [Fact]
    public async Task DeleteHotelAsync_ReturnsFalseWhenHotelDoesNotExist()
    {
        // Arrange
        const int hotelId = 404;
        var repository = new Mock<IHotelRepo>();
        repository.Setup(hotelRepo => hotelRepo.GetHotelById(hotelId)).ReturnsAsync((Hotel?)null);
        var service = new HotelService(repository.Object);

        // Act
        var result = await service.DeleteHotelAsync(hotelId);

        // Assert
        Assert.False(result);
        repository.Verify(hotelRepo => hotelRepo.DeleteHotelAsync(It.IsAny<Hotel>()), Times.Never);
    }

    [Fact]
    public async Task DeleteHotelAsync_DeletesFoundHotel()
    {
        // Arrange
        const int hotelId = 4;
        var hotel = new Hotel { HotelId = hotelId };
        var repository = new Mock<IHotelRepo>();
        repository.Setup(hotelRepo => hotelRepo.GetHotelById(hotelId)).ReturnsAsync(hotel);
        repository.Setup(hotelRepo => hotelRepo.DeleteHotelAsync(hotel)).ReturnsAsync(true);
        var service = new HotelService(repository.Object);

        // Act
        var result = await service.DeleteHotelAsync(hotelId);

        // Assert
        Assert.True(result);
        repository.Verify(hotelRepo => hotelRepo.GetHotelById(hotelId), Times.Once);
        repository.Verify(hotelRepo => hotelRepo.DeleteHotelAsync(hotel), Times.Once);
    }

    [Fact]
    public async Task GetHotelByName_ReturnsMatchingHotelsFromRepository()
    {
        // Arrange
        const string name = "Harbor";
        var hotels = new List<Hotel> { new() { HotelName = "Harbor Hotel" } };
        var repository = new Mock<IHotelRepo>();
        repository.Setup(hotelRepo => hotelRepo.GetHotelByName(name)).ReturnsAsync(hotels);
        var service = new HotelService(repository.Object);

        // Act
        var result = await service.GetHotelByName(name);

        // Assert
        Assert.Same(hotels, result);
        repository.Verify(hotelRepo => hotelRepo.GetHotelByName(name), Times.Once);
    }
}
