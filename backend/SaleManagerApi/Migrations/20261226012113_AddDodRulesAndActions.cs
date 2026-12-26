using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SaleManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class AddDodRulesAndActions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "dod_actions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TonKhoHienTaiId = table.Column<int>(type: "integer", nullable: true),
                    KhohangId = table.Column<int>(type: "integer", nullable: false),
                    ViTri = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    MaHang = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TenSanPham = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    NgaySanXuat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    HanSuDung = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    SoLuongTon = table.Column<int>(type: "integer", nullable: false),
                    SoPalletChan = table.Column<int>(type: "integer", nullable: true),
                    SoThungLe = table.Column<int>(type: "integer", nullable: true),
                    DodLevel = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    TrangThaiDOD = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    IsMarked = table.Column<bool>(type: "boolean", nullable: false),
                    NhanDod = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    MarkedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    MarkedBy = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ChecklistJson = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    LoaiDeXuat = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    NoiDungDeXuat = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    TrangThaiXuLy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NguoiThucHien = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    NguoiDuyet = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    NgayDuyet = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    GhiChu = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dod_actions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "dod_rules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RuleScope = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    MaSanPham = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    RuleName = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    PackType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PackSize = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    ShelfLifeDays = table.Column<int>(type: "integer", nullable: false),
                    DurabilityDays = table.Column<int>(type: "integer", nullable: true),
                    NormalDays = table.Column<int>(type: "integer", nullable: false),
                    FocusDays = table.Column<int>(type: "integer", nullable: false),
                    NewFocusDays = table.Column<int>(type: "integer", nullable: true),
                    ClearanceDays = table.Column<int>(type: "integer", nullable: false),
                    DisposalDays = table.Column<int>(type: "integer", nullable: false),
                    Note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dod_rules", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "dod_actions");

            migrationBuilder.DropTable(
                name: "dod_rules");
        }
    }
}
