using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChorePoint.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261202212505_AddCompletionStreakResetsAtAndResetJobIdToKidChore : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "StreakLastUpdated",
            table: "KidChore",
            newName: "CompletionStreakResetsAt");

        migrationBuilder.AddColumn<string>(
            name: "ResetJobId",
            table: "KidChore",
            type: "character varying(100)",
            maxLength: 100,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ResetJobId",
            table: "KidChore");

        migrationBuilder.RenameColumn(
            name: "CompletionStreakResetsAt",
            table: "KidChore",
            newName: "StreakLastUpdated");
    }
}
