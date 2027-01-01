using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DPMS.Migrations;

/// <inheritdoc />
public partial class _20270101151451_PatientsLookupsRelation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Gender",
            table: "Patients");

        migrationBuilder.AddColumn<long>(
            name: "GenderId",
            table: "Patients",
            type: "bigint",
            nullable: false);

        migrationBuilder.CreateIndex(
            name: "IX_Patients_GenderId",
            table: "Patients",
            column: "GenderId");

        migrationBuilder.AddForeignKey(
            name: "FK_Patients_Lookups_GenderId",
            table: "Patients",
            column: "GenderId",
            principalTable: "Lookups",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Patients_Lookups_GenderId",
            table: "Patients");

        migrationBuilder.DropIndex(
            name: "IX_Patients_GenderId",
            table: "Patients");

        migrationBuilder.DropColumn(
            name: "GenderId",
            table: "Patients");

        migrationBuilder.AddColumn<string>(
            name: "Gender",
            table: "Patients",
            type: "nvarchar(30)",
            maxLength: 30,
            nullable: false,
            defaultValue: "");
    }
}
