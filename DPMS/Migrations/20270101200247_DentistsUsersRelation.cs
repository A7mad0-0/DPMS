using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DPMS.Migrations;

/// <inheritdoc />
public partial class _20270101200247_DentistsUsersRelation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<long>(
            name: "UserId",
            table: "Dentists",
            type: "bigint",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Dentists_UserId",
            table: "Dentists",
            column: "UserId",
            unique: true,
            filter: "[UserId] IS NOT NULL");

        migrationBuilder.AddForeignKey(
            name: "FK_Dentists_Users_UserId",
            table: "Dentists",
            column: "UserId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Dentists_Users_UserId",
            table: "Dentists");

        migrationBuilder.DropIndex(
            name: "IX_Dentists_UserId",
            table: "Dentists");

        migrationBuilder.DropColumn(
            name: "UserId",
            table: "Dentists");
    }
}
