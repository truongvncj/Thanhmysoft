using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SaleManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class AddPickerTicketConfirmLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "picker_ticket_confirm_logs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PickerTicketId = table.Column<int>(type: "integer", nullable: false),
                    PickerTicketItemId = table.Column<int>(type: "integer", nullable: false),
                    MaSanPham = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    TenSanPham = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ViTriYeuCau = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    ViTriThucTe = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    SoLuongDaCau = table.Column<int>(type: "integer", nullable: false),
                    DonViTinh = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ConfirmedByMnv = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ConfirmedByName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    ConfirmedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_picker_ticket_confirm_logs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_picker_ticket_confirm_logs_picker_ticket_items_PickerTicket~",
                        column: x => x.PickerTicketItemId,
                        principalTable: "picker_ticket_items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_picker_ticket_confirm_logs_picker_tickets_PickerTicketId",
                        column: x => x.PickerTicketId,
                        principalTable: "picker_tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_picker_ticket_confirm_logs_PickerTicketId_PickerTicketItemId",
                table: "picker_ticket_confirm_logs",
                columns: new[] { "PickerTicketId", "PickerTicketItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_picker_ticket_confirm_logs_PickerTicketItemId",
                table: "picker_ticket_confirm_logs",
                column: "PickerTicketItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "picker_ticket_confirm_logs");
        }
    }
}
