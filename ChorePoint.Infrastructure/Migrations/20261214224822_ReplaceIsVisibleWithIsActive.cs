using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChorePoint.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261214224822_ReplaceIsVisibleWithIsActive : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "IsVisible",
            table: "KidShopItems",
            newName: "IsActive");

        migrationBuilder.RenameColumn(
            name: "IsVisible",
            table: "KidChores",
            newName: "IsActive");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "IsActive",
            table: "KidShopItems",
            newName: "IsVisible");

        migrationBuilder.RenameColumn(
            name: "IsActive",
            table: "KidChores",
            newName: "IsVisible");
    }
}
