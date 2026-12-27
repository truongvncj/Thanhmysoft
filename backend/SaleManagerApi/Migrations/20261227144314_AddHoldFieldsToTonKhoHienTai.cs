using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaleManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class AddHoldFieldsToTonKhoHienTai : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "HoldAt",
                table: "tonkhohientai",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HoldBy",
                table: "tonkhohientai",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HoldNote",
                table: "tonkhohientai",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsHold",
                table: "tonkhohientai",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HoldAt",
                table: "tonkhohientai");

            migrationBuilder.DropColumn(
                name: "HoldBy",
                table: "tonkhohientai");

            migrationBuilder.DropColumn(
                name: "HoldNote",
                table: "tonkhohientai");

            migrationBuilder.DropColumn(
                name: "IsHold",
                table: "tonkhohientai");
        }
    }
}
