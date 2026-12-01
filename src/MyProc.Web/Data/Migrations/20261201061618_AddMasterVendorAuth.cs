using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MyProc.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMasterVendorAuth : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "master_vendor",
                schema: "public",
                columns: table => new
                {
                    vendor_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    r_vendor_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    vendor_login_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    vendor_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    password_hash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    flag_initial_change_password = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    date_last_change_password = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    active_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "PENDING"),
                    last_login_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    request_date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    approve_date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    modify_date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    modify_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_master_vendor", x => x.vendor_id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_master_vendor_active_status",
                schema: "public",
                table: "master_vendor",
                column: "active_status");

            migrationBuilder.CreateIndex(
                name: "ix_master_vendor_email",
                schema: "public",
                table: "master_vendor",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_master_vendor_r_vendor_id",
                schema: "public",
                table: "master_vendor",
                column: "r_vendor_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_master_vendor_vendor_login_code",
                schema: "public",
                table: "master_vendor",
                column: "vendor_login_code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "master_vendor",
                schema: "public");
        }
    }
}
