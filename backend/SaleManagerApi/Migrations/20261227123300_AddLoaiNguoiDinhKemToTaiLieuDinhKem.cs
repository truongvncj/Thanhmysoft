using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaleManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class AddLoaiNguoiDinhKemToTaiLieuDinhKem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "loai_nguoi_dinh_kem",
                table: "tailieudinhkem",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_tailieudinhkem_loai_nguoi_dinh_kem",
                table: "tailieudinhkem",
                column: "loai_nguoi_dinh_kem");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tailieudinhkem_loai_nguoi_dinh_kem",
                table: "tailieudinhkem");

            migrationBuilder.DropColumn(
                name: "loai_nguoi_dinh_kem",
                table: "tailieudinhkem");
        }
    }
}
