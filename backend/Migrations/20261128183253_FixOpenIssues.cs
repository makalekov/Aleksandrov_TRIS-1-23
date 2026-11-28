using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class FixOpenIssues : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("CREATE SEQUENCE cable_tickets_number_seq START WITH 100;");
            migrationBuilder.Sql("SELECT setval('cable_tickets_number_seq', GREATEST(COALESCE((SELECT MAX(substring(number FROM '[0-9]+$')::bigint) FROM cable_tickets), 100), 100), true);");
            migrationBuilder.DropCheckConstraint(
                name: "users_role_check",
                table: "users");

            migrationBuilder.AlterColumn<string>(
                name: "role",
                table: "users",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "login",
                table: "users",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "password_hash",
                table: "users",
                type: "text",
                nullable: true);

            migrationBuilder.Sql("UPDATE users SET password_hash = 'AQAAAAIAAYagAAAAECnf/c4biJBN7xja/Qpy/QRgTnchYdkglqX4K4A0JgN8wHRseFgi+m7wNaxAnMSATA==' WHERE login = 'dispatcher.demo';");
            migrationBuilder.Sql("UPDATE users SET password_hash = 'AQAAAAIAAYagAAAAEBxEpdoMCD0zdKvY5PDisZZsgsoC8jHVQmdkt7HNUgd2Ze6VAilYKHOK4tZ246IC+Q==' WHERE login = 'electrician.demo';");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "network_sites",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "cable_tickets",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "number",
                table: "cable_tickets",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                defaultValueSql: "'КБ-' || nextval('cable_tickets_number_seq')::text",
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddCheckConstraint(
                name: "users_role_check",
                table: "users",
                sql: "role IN ('Dispatcher', 'Electrician', 'Manager')");

            migrationBuilder.CreateIndex(
                name: "cable_tickets_created_at_idx",
                table: "cable_tickets",
                column: "created_at",
                descending: new[] { true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "users_role_check",
                table: "users");

            migrationBuilder.DropIndex(
                name: "cable_tickets_created_at_idx",
                table: "cable_tickets");

            migrationBuilder.DropColumn(
                name: "password_hash",
                table: "users");

            migrationBuilder.Sql("DELETE FROM users WHERE role = 'Manager';");

            migrationBuilder.AlterColumn<string>(
                name: "role",
                table: "users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(16)",
                oldMaxLength: 16);

            migrationBuilder.AlterColumn<string>(
                name: "login",
                table: "users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "network_sites",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "cable_tickets",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(16)",
                oldMaxLength: 16);

            migrationBuilder.AlterColumn<string>(
                name: "number",
                table: "cable_tickets",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(16)",
                oldMaxLength: 16,
                oldDefaultValueSql: "'КБ-' || nextval('cable_tickets_number_seq')::text");

            migrationBuilder.AddCheckConstraint(
                name: "users_role_check",
                table: "users",
                sql: "role IN ('Dispatcher', 'Electrician')");

            migrationBuilder.DropSequence(name: "cable_tickets_number_seq");
        }
    }
}
