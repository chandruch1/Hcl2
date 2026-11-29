using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hotelmanagement.api.Migrations
{
    /// <inheritdoc />
    public partial class CreateIndexHotel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "HotelMail",
                table: "Hotels",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Hotels_HotelMail",
                table: "Hotels",
                column: "HotelMail",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Hotels_HotelMail",
                table: "Hotels");

            migrationBuilder.AlterColumn<string>(
                name: "HotelMail",
                table: "Hotels",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
