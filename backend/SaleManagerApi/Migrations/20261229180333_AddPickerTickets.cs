using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SaleManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class AddPickerTickets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "picker_tickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DanhsachxetrongkhoId = table.Column<Guid>(type: "uuid", nullable: false),
                    KhohangId = table.Column<int>(type: "integer", nullable: false),
                    TicketType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    BienSo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Sothe = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TenLaiXe = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    TenNhaThauVanTai = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    PickerMnv = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PickerName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    PickedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_picker_tickets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "picker_ticket_items",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PickerTicketId = table.Column<int>(type: "integer", nullable: false),
                    MaSanPham = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    TenSanPham = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ViTriYeuCau = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    SoLuongYeuCau = table.Column<int>(type: "integer", nullable: false),
                    SoLuongChanYeuCau = table.Column<int>(type: "integer", nullable: false),
                    SoLuongLeYeuCau = table.Column<int>(type: "integer", nullable: false),
                    DonViTinh = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ViTriThucTe = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    SoLuongThucTe = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_picker_ticket_items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_picker_ticket_items_picker_tickets_PickerTicketId",
                        column: x => x.PickerTicketId,
                        principalTable: "picker_tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_picker_ticket_items_PickerTicketId",
                table: "picker_ticket_items",
                column: "PickerTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_picker_tickets_DanhsachxetrongkhoId_TicketType",
                table: "picker_tickets",
                columns: new[] { "DanhsachxetrongkhoId", "TicketType" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "picker_ticket_items");

            migrationBuilder.DropTable(
                name: "picker_tickets");
        }
    }
}
