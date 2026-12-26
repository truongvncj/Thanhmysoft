using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaleManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class AddSoLuongAndDonViTinhToPhatSinhAndXuatKhoTam : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DonViTinh",
                table: "xuatkhotam",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SoLuong",
                table: "xuatkhotam",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "DonViTinh",
                table: "phatsinhsanpham",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SoLuong",
                table: "phatsinhsanpham",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DonViTinh",
                table: "xuatkhotam");

            migrationBuilder.DropColumn(
                name: "SoLuong",
                table: "xuatkhotam");

            migrationBuilder.DropColumn(
                name: "DonViTinh",
                table: "phatsinhsanpham");

            migrationBuilder.DropColumn(
                name: "SoLuong",
                table: "phatsinhsanpham");
        }
    }
}
