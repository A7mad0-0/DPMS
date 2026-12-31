using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DPMS.Migrations;

/// <inheritdoc />
public partial class _20261231153151_DentistsSpecialtiesRelation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_Dentists_SpecialtyId",
            table: "Dentists",
            column: "SpecialtyId");

        migrationBuilder.AddForeignKey(
            name: "FK_Dentists_Specialties_SpecialtyId",
            table: "Dentists",
            column: "SpecialtyId",
            principalTable: "Specialties",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Dentists_Specialties_SpecialtyId",
            table: "Dentists");

        migrationBuilder.DropIndex(
            name: "IX_Dentists_SpecialtyId",
            table: "Dentists");
    }
}
