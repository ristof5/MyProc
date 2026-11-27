using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MyProc.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.CreateTable(
                name: "config_role",
                schema: "public",
                columns: table => new
                {
                    role_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    role_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    role_description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    status_role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "ACTIVE"),
                    modify_date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    modify_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_config_role", x => x.role_id);
                });

            migrationBuilder.CreateTable(
                name: "master_user",
                schema: "public",
                columns: table => new
                {
                    user_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    r_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    first_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    last_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    site = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    department = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    position = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    role_id = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "PENDING"),
                    password_hash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    flag_initial_change_password = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    date_last_change_password = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    last_login_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    request_date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    approve_date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    modify_date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    modify_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_master_user", x => x.user_id);
                    table.ForeignKey(
                        name: "fk_master_user_config_role_role_id",
                        column: x => x.role_id,
                        principalSchema: "public",
                        principalTable: "config_role",
                        principalColumn: "role_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_config_role_role_name",
                schema: "public",
                table: "config_role",
                column: "role_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_master_user_email",
                schema: "public",
                table: "master_user",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_master_user_r_user_id",
                schema: "public",
                table: "master_user",
                column: "r_user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_master_user_role_id",
                schema: "public",
                table: "master_user",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "ix_master_user_status",
                schema: "public",
                table: "master_user",
                column: "status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "master_user",
                schema: "public");

            migrationBuilder.DropTable(
                name: "config_role",
                schema: "public");
        }
    }
}
