using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SaleManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class AddSystemLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                @"ALTER TABLE nhavantai ADD COLUMN IF NOT EXISTS islocked boolean NOT NULL DEFAULT FALSE;");

            migrationBuilder.CreateTable(
                name: "system_logs",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    log_category = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    action_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    module = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    username = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    user_display_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    user_role = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    location = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    ip_address = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    mac_address = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    device_info = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    doc_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    http_method = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    request_path = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    status_code = table.Column<int>(type: "integer", nullable: false),
                    is_success = table.Column<bool>(type: "boolean", nullable: false),
                    summary = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    detail_json = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_system_logs", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_system_logs_created_at",
                table: "system_logs",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "IX_system_logs_doc_id",
                table: "system_logs",
                column: "doc_id");

            migrationBuilder.CreateIndex(
                name: "IX_system_logs_log_category_created_at",
                table: "system_logs",
                columns: new[] { "log_category", "created_at" });

            migrationBuilder.CreateIndex(
                name: "IX_system_logs_module_created_at",
                table: "system_logs",
                columns: new[] { "module", "created_at" });

            migrationBuilder.CreateIndex(
                name: "IX_system_logs_username",
                table: "system_logs",
                column: "username");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "system_logs");

            migrationBuilder.DropColumn(
                name: "islocked",
                table: "nhavantai");
        }
    }
}
