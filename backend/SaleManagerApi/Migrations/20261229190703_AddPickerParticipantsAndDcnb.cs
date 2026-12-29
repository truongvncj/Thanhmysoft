using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SaleManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class AddPickerParticipantsAndDcnb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LenhDieuChuyenNoiBoId",
                table: "picker_tickets",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ViTriDi",
                table: "picker_ticket_items",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ViTriDi",
                table: "picker_ticket_confirm_logs",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "picker_ticket_participants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PickerTicketId = table.Column<int>(type: "integer", nullable: false),
                    PickerMnv = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PickerName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    IsPrimary = table.Column<bool>(type: "boolean", nullable: false),
                    JoinedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_picker_ticket_participants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_picker_ticket_participants_picker_tickets_PickerTicketId",
                        column: x => x.PickerTicketId,
                        principalTable: "picker_tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_picker_tickets_LenhDieuChuyenNoiBoId",
                table: "picker_tickets",
                column: "LenhDieuChuyenNoiBoId");

            migrationBuilder.CreateIndex(
                name: "IX_picker_ticket_participants_PickerTicketId_PickerMnv",
                table: "picker_ticket_participants",
                columns: new[] { "PickerTicketId", "PickerMnv" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "picker_ticket_participants");

            migrationBuilder.DropIndex(
                name: "IX_picker_tickets_LenhDieuChuyenNoiBoId",
                table: "picker_tickets");

            migrationBuilder.DropColumn(
                name: "LenhDieuChuyenNoiBoId",
                table: "picker_tickets");

            migrationBuilder.DropColumn(
                name: "ViTriDi",
                table: "picker_ticket_items");

            migrationBuilder.DropColumn(
                name: "ViTriDi",
                table: "picker_ticket_confirm_logs");
        }
    }
}
