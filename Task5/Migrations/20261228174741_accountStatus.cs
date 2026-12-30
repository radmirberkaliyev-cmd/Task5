using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Task5.Migrations;

/// <inheritdoc />
public partial class _20261228174741_accountStatus : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IsBlocked",
            table: "AspNetUsers");

        migrationBuilder.AddColumn<int>(
            name: "AccountStatus",
            table: "AspNetUsers",
            type: "integer",
            nullable: false,
            defaultValue: 0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "AccountStatus",
            table: "AspNetUsers");

        migrationBuilder.AddColumn<bool>(
            name: "IsBlocked",
            table: "AspNetUsers",
            type: "boolean",
            nullable: false,
            defaultValue: false);
    }
}
