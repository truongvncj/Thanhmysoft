using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaleManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class AddPalletCapacityToLayoutkho : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "pallet_length",
                table: "layoutkho",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "pallet_width",
                table: "layoutkho",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "pallet_length",
                table: "layoutkho");

            migrationBuilder.DropColumn(
                name: "pallet_width",
                table: "layoutkho");
        }
    }
}
