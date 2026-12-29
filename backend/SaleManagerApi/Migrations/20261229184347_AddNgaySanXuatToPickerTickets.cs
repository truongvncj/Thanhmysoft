using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaleManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class AddNgaySanXuatToPickerTickets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "NgaySanXuat",
                table: "picker_ticket_items",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgaySanXuat",
                table: "picker_ticket_confirm_logs",
                type: "timestamp without time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NgaySanXuat",
                table: "picker_ticket_items");

            migrationBuilder.DropColumn(
                name: "NgaySanXuat",
                table: "picker_ticket_confirm_logs");
        }
    }
}
