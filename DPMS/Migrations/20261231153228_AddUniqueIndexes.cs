using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DPMS.Migrations;

/// <inheritdoc />
public partial class _20261231153228_AddUniqueIndexes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_Specialties_Name",
            table: "Specialties",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Patients_NationalId",
            table: "Patients",
            column: "NationalId",
            unique: true,
            filter: "[NationalId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Dentists_LicenseNumber",
            table: "Dentists",
            column: "LicenseNumber",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Specialties_Name",
            table: "Specialties");

        migrationBuilder.DropIndex(
            name: "IX_Patients_NationalId",
            table: "Patients");

        migrationBuilder.DropIndex(
            name: "IX_Dentists_LicenseNumber",
            table: "Dentists");
    }
}
