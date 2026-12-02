using Hotelmanagement.api.Controllers;
using Hotelmanagement.api.DTOs;
using Hotelmanagement.api.Model;
using Hotelmanagement.api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Hotelmanagement.api.Tests.Controllers;

public class HotelControllerTests
{
    [Fact]
    public async Task GetHotelAsync_ReturnsHotelsFromService()
    {
        // Arrange
        var hotels = new List<Hotel> { new() { HotelId = 1, HotelName = "Harbor Hotel" } };
        var service = new Mock<IHotelService>();
        service.Setup(hotelService => hotelService.GetHotelAsync()).ReturnsAsync(hotels);
        var controller = new HotelController(service.Object);

        // Act
        var result = await controller.GetHotelAsync();

        // Assert
        var response = Assert.IsType<OkObjectResult>(result);
        Assert.Same(hotels, response.Value);
        service.Verify(hotelService => hotelService.GetHotelAsync(), Times.Once);
    }

    [Fact]
    public async Task AddHotelAsync_ReturnsConflictWhenHotelAlreadyExists()
    {
        // Arrange
        var dto = new AddHotelDto { HotelMail = "hotel@example.com" };
        var service = new Mock<IHotelService>();
        service.Setup(hotelService => hotelService.IsExsist(dto.HotelMail)).ReturnsAsync(true);
        var controller = new HotelController(service.Object);

        // Act
        var result = await controller.AddHotelAsync(dto);

        // Assert
        Assert.IsType<ConflictObjectResult>(result);
        service.Verify(hotelService => hotelService.AddHotelAsync(It.IsAny<Hotel>()), Times.Never);
    }

    [Fact]
    public async Task AddHotelAsync_CreatesHotelWhenItDoesNotExist()
    {
        // Arrange
        var dto = new AddHotelDto
        {
            HotelName = "Harbor Hotel",
            HotelMail = "hotel@example.com",
            HotelPhoneNo = 123456789,
            TotalRooms = 30,
            AvailableRooms = 25,
            HotelAddress = "12 Bay Street",
            OwnerName = "Avery"
        };
        var createdHotel = new Hotel { HotelId = 4, HotelName = dto.HotelName, HotelMail = dto.HotelMail };
        var service = new Mock<IHotelService>();
        service.Setup(hotelService => hotelService.IsExsist(dto.HotelMail)).ReturnsAsync(false);
        service.Setup(hotelService => hotelService.AddHotelAsync(It.Is<Hotel>(hotel =>
            hotel.HotelName == dto.HotelName &&
            hotel.HotelMail == dto.HotelMail &&
            hotel.HotelPhoneNo == dto.HotelPhoneNo &&
            hotel.TotalRooms == dto.TotalRooms &&
            hotel.AvailableRooms == dto.AvailableRooms &&
            hotel.HotelAddress == dto.HotelAddress &&
            hotel.OwnerName == dto.OwnerName))).ReturnsAsync(createdHotel);
        var controller = new HotelController(service.Object);

        // Act
        var result = await controller.AddHotelAsync(dto);

        // Assert
        var response = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(HotelController.GetHotelById), response.ActionName);
        Assert.Equal(createdHotel.HotelId, response.RouteValues!["id"]);
        Assert.Same(createdHotel, response.Value);
        service.Verify(hotelService => hotelService.AddHotelAsync(It.IsAny<Hotel>()), Times.Once);
    }

    [Fact]
    public async Task GetHotelById_ReturnsHotelFromService()
    {
        // Arrange
        var hotel = new Hotel { HotelId = 9, HotelName = "City Hotel" };
        var service = new Mock<IHotelService>();
        service.Setup(hotelService => hotelService.GetHotelById(hotel.HotelId)).ReturnsAsync(hotel);
        var controller = new HotelController(service.Object);

        // Act
        var result = await controller.GetHotelById(hotel.HotelId);

        // Assert
        var response = Assert.IsType<OkObjectResult>(result);
        Assert.Same(hotel, response.Value);
        service.Verify(hotelService => hotelService.GetHotelById(hotel.HotelId), Times.Once);
    }

    [Fact]
    public async Task UpdateHotel_ReturnsNotFoundWhenHotelDoesNotExist()
    {
        // Arrange
        const int hotelId = 99;
        var dto = new UpdateHoteldto { HotelName = "Updated Hotel" };
        var service = new Mock<IHotelService>();
        service.Setup(hotelService => hotelService.UpdateHotelAsync(hotelId, dto))
            .ReturnsAsync((Hotel)null!);
        var controller = new HotelController(service.Object);

        // Act
        var result = await controller.UpdateHotel(hotelId, dto);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
        service.Verify(hotelService => hotelService.UpdateHotelAsync(hotelId, dto), Times.Once);
    }

    [Fact]
    public async Task UpdateHotel_ReturnsUpdatedHotel()
    {
        // Arrange
        const int hotelId = 3;
        var dto = new UpdateHoteldto { HotelName = "Updated Hotel" };
        var hotel = new Hotel { HotelId = hotelId, HotelName = dto.HotelName };
        var service = new Mock<IHotelService>();
        service.Setup(hotelService => hotelService.UpdateHotelAsync(hotelId, dto)).ReturnsAsync(hotel);
        var controller = new HotelController(service.Object);

        // Act
        var result = await controller.UpdateHotel(hotelId, dto);

        // Assert
        var response = Assert.IsType<OkObjectResult>(result);
        Assert.Same(hotel, response.Value);
    }

    [Fact]
    public async Task DeleteHotel_ReturnsNotFoundWhenHotelCannotBeDeleted()
    {
        // Arrange
        const int hotelId = 404;
        var service = new Mock<IHotelService>();
        service.Setup(hotelService => hotelService.DeleteHotelAsync(hotelId)).ReturnsAsync(false);
        var controller = new HotelController(service.Object);

        // Act
        var result = await controller.DeleteHotel(hotelId);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
        service.Verify(hotelService => hotelService.DeleteHotelAsync(hotelId), Times.Once);
    }

    [Fact]
    public async Task DeleteHotel_ReturnsSuccessWhenHotelIsDeleted()
    {
        // Arrange
        const int hotelId = 4;
        var service = new Mock<IHotelService>();
        service.Setup(hotelService => hotelService.DeleteHotelAsync(hotelId)).ReturnsAsync(true);
        var controller = new HotelController(service.Object);

        // Act
        var result = await controller.DeleteHotel(hotelId);

        // Assert
        Assert.IsType<OkObjectResult>(result);
        service.Verify(hotelService => hotelService.DeleteHotelAsync(hotelId), Times.Once);
    }

    [Fact]
    public async Task GetHotelByName_ReturnsMatchingHotels()
    {
        // Arrange
        const string searchName = "Harbor";
        var hotels = new List<Hotel> { new() { HotelName = "Harbor Hotel" } };
        var service = new Mock<IHotelService>();
        service.Setup(hotelService => hotelService.GetHotelByName(searchName)).ReturnsAsync(hotels);
        var controller = new HotelController(service.Object);

        // Act
        var result = await controller.GetHotelByName(searchName);

        // Assert
        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(hotels, response.Value);
        service.Verify(hotelService => hotelService.GetHotelByName(searchName), Times.Once);
    }
}
