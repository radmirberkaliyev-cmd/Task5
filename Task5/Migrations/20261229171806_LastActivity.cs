using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Task5.Migrations;

/// <inheritdoc />
public partial class _20261229171806_LastActivity : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "LastActivity",
            table: "AspNetUsers",
            type: "timestamp with time zone",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "LastActivity",
            table: "AspNetUsers");
    }
}
