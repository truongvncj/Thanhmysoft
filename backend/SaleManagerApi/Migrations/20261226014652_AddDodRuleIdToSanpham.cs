using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaleManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class AddDodRuleIdToSanpham : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DodRuleId",
                table: "sanpham",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_sanpham_DodRuleId",
                table: "sanpham",
                column: "DodRuleId");

            migrationBuilder.AddForeignKey(
                name: "FK_sanpham_dod_rules_DodRuleId",
                table: "sanpham",
                column: "DodRuleId",
                principalTable: "dod_rules",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_sanpham_dod_rules_DodRuleId",
                table: "sanpham");

            migrationBuilder.DropIndex(
                name: "IX_sanpham_DodRuleId",
                table: "sanpham");

            migrationBuilder.DropColumn(
                name: "DodRuleId",
                table: "sanpham");
        }
    }
}
