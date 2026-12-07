using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChorePoint.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261204215024_AddKidChoreAndKidShopItemAsDbSets : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_KidChore_Chores_ChoreId",
            table: "KidChore");

        migrationBuilder.DropForeignKey(
            name: "FK_KidChore_Kids_KidId",
            table: "KidChore");

        migrationBuilder.DropForeignKey(
            name: "FK_KidShopItem_Kids_KidId",
            table: "KidShopItem");

        migrationBuilder.DropForeignKey(
            name: "FK_KidShopItem_ShopItems_ShopItemId",
            table: "KidShopItem");

        migrationBuilder.DropPrimaryKey(
            name: "PK_KidShopItem",
            table: "KidShopItem");

        migrationBuilder.DropPrimaryKey(
            name: "PK_KidChore",
            table: "KidChore");

        migrationBuilder.RenameTable(
            name: "KidShopItem",
            newName: "KidShopItems");

        migrationBuilder.RenameTable(
            name: "KidChore",
            newName: "KidChores");

        migrationBuilder.RenameIndex(
            name: "IX_KidShopItem_ShopItemId",
            table: "KidShopItems",
            newName: "IX_KidShopItems_ShopItemId");

        migrationBuilder.RenameIndex(
            name: "IX_KidChore_KidId",
            table: "KidChores",
            newName: "IX_KidChores_KidId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_KidShopItems",
            table: "KidShopItems",
            columns: new[] { "KidId", "ShopItemId" });

        migrationBuilder.AddPrimaryKey(
            name: "PK_KidChores",
            table: "KidChores",
            columns: new[] { "ChoreId", "KidId" });

        migrationBuilder.AddForeignKey(
            name: "FK_KidChores_Chores_ChoreId",
            table: "KidChores",
            column: "ChoreId",
            principalTable: "Chores",
            principalColumn: "ChoreId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_KidChores_Kids_KidId",
            table: "KidChores",
            column: "KidId",
            principalTable: "Kids",
            principalColumn: "KidId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_KidShopItems_Kids_KidId",
            table: "KidShopItems",
            column: "KidId",
            principalTable: "Kids",
            principalColumn: "KidId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_KidShopItems_ShopItems_ShopItemId",
            table: "KidShopItems",
            column: "ShopItemId",
            principalTable: "ShopItems",
            principalColumn: "ShopItemId",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_KidChores_Chores_ChoreId",
            table: "KidChores");

        migrationBuilder.DropForeignKey(
            name: "FK_KidChores_Kids_KidId",
            table: "KidChores");

        migrationBuilder.DropForeignKey(
            name: "FK_KidShopItems_Kids_KidId",
            table: "KidShopItems");

        migrationBuilder.DropForeignKey(
            name: "FK_KidShopItems_ShopItems_ShopItemId",
            table: "KidShopItems");

        migrationBuilder.DropPrimaryKey(
            name: "PK_KidShopItems",
            table: "KidShopItems");

        migrationBuilder.DropPrimaryKey(
            name: "PK_KidChores",
            table: "KidChores");

        migrationBuilder.RenameTable(
            name: "KidShopItems",
            newName: "KidShopItem");

        migrationBuilder.RenameTable(
            name: "KidChores",
            newName: "KidChore");

        migrationBuilder.RenameIndex(
            name: "IX_KidShopItems_ShopItemId",
            table: "KidShopItem",
            newName: "IX_KidShopItem_ShopItemId");

        migrationBuilder.RenameIndex(
            name: "IX_KidChores_KidId",
            table: "KidChore",
            newName: "IX_KidChore_KidId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_KidShopItem",
            table: "KidShopItem",
            columns: new[] { "KidId", "ShopItemId" });

        migrationBuilder.AddPrimaryKey(
            name: "PK_KidChore",
            table: "KidChore",
            columns: new[] { "ChoreId", "KidId" });

        migrationBuilder.AddForeignKey(
            name: "FK_KidChore_Chores_ChoreId",
            table: "KidChore",
            column: "ChoreId",
            principalTable: "Chores",
            principalColumn: "ChoreId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_KidChore_Kids_KidId",
            table: "KidChore",
            column: "KidId",
            principalTable: "Kids",
            principalColumn: "KidId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_KidShopItem_Kids_KidId",
            table: "KidShopItem",
            column: "KidId",
            principalTable: "Kids",
            principalColumn: "KidId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_KidShopItem_ShopItems_ShopItemId",
            table: "KidShopItem",
            column: "ShopItemId",
            principalTable: "ShopItems",
            principalColumn: "ShopItemId",
            onDelete: ReferentialAction.Cascade);
    }
}
