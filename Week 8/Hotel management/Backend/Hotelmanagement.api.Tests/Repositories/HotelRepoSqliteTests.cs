using Hotelmanagement.api.Data;
using Hotelmanagement.api.Model;
using Hotelmanagement.api.Repositories.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Hotelmanagement.api.Tests.Repositories;

public class HotelRepoSqliteTests
{
    [Fact]
    public async Task AddHotelAsync_PersistsHotelInSqlite()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var repository = new HotelRepo(context);
        var hotel = new Hotel
        {
            HotelName = "Harbor Hotel",
            HotelMail = "harbor@example.com",
            HotelPhoneNo = 123456789,
            TotalRooms = 30,
            AvailableRooms = 25,
            HotelAddress = "12 Bay Street",
            OwnerName = "Avery"
        };

        await repository.AddHotelAsync(hotel);

        var persistedHotel = await repository.GetHotelById(hotel.HotelId);

        Assert.NotNull(persistedHotel);
        Assert.Equal(hotel.HotelName, persistedHotel.HotelName);
        Assert.True(await repository.IsExsist(hotel.HotelMail));
    }
}
