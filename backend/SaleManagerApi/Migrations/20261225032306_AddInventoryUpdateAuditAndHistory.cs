using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SaleManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class AddInventoryUpdateAuditAndHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CheckStatus",
                table: "phatsinhsanpham",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChenhLechUpdate",
                table: "phatsinhsanpham",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsVerifiedExact",
                table: "phatsinhsanpham",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastUpdateTonKhoTime",
                table: "phatsinhsanpham",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SoLuongThayDoi",
                table: "phatsinhsanpham",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StatusUpdateTonKho",
                table: "phatsinhsanpham",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TonKhoHienTaiId",
                table: "phatsinhsanpham",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TonKhoKyVong",
                table: "phatsinhsanpham",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TonKhoSauUpdate",
                table: "phatsinhsanpham",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TonKhoTruocUpdate",
                table: "phatsinhsanpham",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdateTonKhoNote",
                table: "phatsinhsanpham",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "tonkhoupdatehistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PhatSinhSanPhamId = table.Column<int>(type: "integer", nullable: false),
                    TonKhoHienTaiId = table.Column<int>(type: "integer", nullable: true),
                    KhohangId = table.Column<int>(type: "integer", nullable: true),
                    MaSanPham = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    TenSanPham = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ViTri = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    LoaiPhatSinh = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LoaiNhapXuat = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SoChungTu = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    ActionType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    TonKhoTruocUpdate = table.Column<int>(type: "integer", nullable: false),
                    SoLuongThayDoi = table.Column<int>(type: "integer", nullable: false),
                    TonKhoKyVong = table.Column<int>(type: "integer", nullable: false),
                    TonKhoSauUpdate = table.Column<int>(type: "integer", nullable: false),
                    ChenhLech = table.Column<int>(type: "integer", nullable: false),
                    StatusUpdateTonKho = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CheckStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IsVerifiedExact = table.Column<bool>(type: "boolean", nullable: false),
                    ErrorMessage = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    NguoiThucHien = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    ThoiGian = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tonkhoupdatehistory", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tonkhoupdatehistory");

            migrationBuilder.DropColumn(
                name: "CheckStatus",
                table: "phatsinhsanpham");

            migrationBuilder.DropColumn(
                name: "ChenhLechUpdate",
                table: "phatsinhsanpham");

            migrationBuilder.DropColumn(
                name: "IsVerifiedExact",
                table: "phatsinhsanpham");

            migrationBuilder.DropColumn(
                name: "LastUpdateTonKhoTime",
                table: "phatsinhsanpham");

            migrationBuilder.DropColumn(
                name: "SoLuongThayDoi",
                table: "phatsinhsanpham");

            migrationBuilder.DropColumn(
                name: "StatusUpdateTonKho",
                table: "phatsinhsanpham");

            migrationBuilder.DropColumn(
                name: "TonKhoHienTaiId",
                table: "phatsinhsanpham");

            migrationBuilder.DropColumn(
                name: "TonKhoKyVong",
                table: "phatsinhsanpham");

            migrationBuilder.DropColumn(
                name: "TonKhoSauUpdate",
                table: "phatsinhsanpham");

            migrationBuilder.DropColumn(
                name: "TonKhoTruocUpdate",
                table: "phatsinhsanpham");

            migrationBuilder.DropColumn(
                name: "UpdateTonKhoNote",
                table: "phatsinhsanpham");
        }
    }
}
