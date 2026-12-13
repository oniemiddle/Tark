using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tark.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261213050844_AddLastWorkspaceId : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "LastWorkspaceId",
            table: "ApplicationSettings",
            type: "TEXT",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "LastWorkspaceId",
            table: "ApplicationSettings");
    }
}
