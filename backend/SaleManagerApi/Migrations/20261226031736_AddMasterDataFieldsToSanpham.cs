using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaleManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class AddMasterDataFieldsToSanpham : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "BlockStacking",
                table: "sanpham",
                type: "numeric(10,2)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCanTet",
                table: "sanpham",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPetCore",
                table: "sanpham",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PackSize",
                table: "sanpham",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PackType",
                table: "sanpham",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ShelfLifeMonths",
                table: "sanpham",
                type: "numeric(10,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BlockStacking",
                table: "sanpham");

            migrationBuilder.DropColumn(
                name: "IsCanTet",
                table: "sanpham");

            migrationBuilder.DropColumn(
                name: "IsPetCore",
                table: "sanpham");

            migrationBuilder.DropColumn(
                name: "PackSize",
                table: "sanpham");

            migrationBuilder.DropColumn(
                name: "PackType",
                table: "sanpham");

            migrationBuilder.DropColumn(
                name: "ShelfLifeMonths",
                table: "sanpham");
        }
    }
}
