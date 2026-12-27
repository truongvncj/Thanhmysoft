using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaleManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class AddTaiLieuDinhKem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tailieudinhkem",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    danhsachxetrongkho_id = table.Column<Guid>(type: "uuid", nullable: false),
                    loai_chung_tu = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    so_chung_tu = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ten_file = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    content_type = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    kich_thuoc = table.Column<long>(type: "bigint", nullable: false),
                    du_lieu_file = table.Column<byte[]>(type: "bytea", nullable: false),
                    gio_dinh_kem = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    user_dinh_kem = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ghi_chu = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tailieudinhkem", x => x.id);
                    table.ForeignKey(
                        name: "FK_tailieudinhkem_Danhsachxetrongkhos_danhsachxetrongkho_id",
                        column: x => x.danhsachxetrongkho_id,
                        principalTable: "Danhsachxetrongkhos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tailieudinhkem_danhsachxetrongkho_id",
                table: "tailieudinhkem",
                column: "danhsachxetrongkho_id");

            migrationBuilder.CreateIndex(
                name: "IX_tailieudinhkem_so_chung_tu",
                table: "tailieudinhkem",
                column: "so_chung_tu");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tailieudinhkem");
        }
    }
}
