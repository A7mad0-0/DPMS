using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DPMS.Migrations;

/// <inheritdoc />
public partial class _20261231163913_SeedLookups : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Lookups",
            columns: new[] { "Id", "MajorCode", "MinorCode", "Name" },
            values: new object[,]
            {
                { 1L, 0, 0, "Patient Gender" },
                { 2L, 0, 1, "Male" },
                { 3L, 0, 2, "Female" },
                { 4L, 0, 3, "Other" },
                { 5L, 0, 4, "Prefer not to say" },
                { 6L, 1, 0, "Appointment Status" },
                { 7L, 1, 1, "Scheduled" },
                { 8L, 1, 2, "Confirmed" },
                { 9L, 1, 3, "Completed" },
                { 10L, 1, 4, "Cancelled" },
                { 11L, 1, 5, "No Show" },
                { 12L, 2, 0, "Payment Method" },
                { 13L, 2, 1, "Cash" },
                { 14L, 2, 2, "Card" },
                { 15L, 2, 3, "Bank Transfer" },
                { 16L, 2, 4, "Insurance" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Lookups",
            keyColumn: "Id",
            keyValue: 1L);

        migrationBuilder.DeleteData(
            table: "Lookups",
            keyColumn: "Id",
            keyValue: 2L);

        migrationBuilder.DeleteData(
            table: "Lookups",
            keyColumn: "Id",
            keyValue: 3L);

        migrationBuilder.DeleteData(
            table: "Lookups",
            keyColumn: "Id",
            keyValue: 4L);

        migrationBuilder.DeleteData(
            table: "Lookups",
            keyColumn: "Id",
            keyValue: 5L);

        migrationBuilder.DeleteData(
            table: "Lookups",
            keyColumn: "Id",
            keyValue: 6L);

        migrationBuilder.DeleteData(
            table: "Lookups",
            keyColumn: "Id",
            keyValue: 7L);

        migrationBuilder.DeleteData(
            table: "Lookups",
            keyColumn: "Id",
            keyValue: 8L);

        migrationBuilder.DeleteData(
            table: "Lookups",
            keyColumn: "Id",
            keyValue: 9L);

        migrationBuilder.DeleteData(
            table: "Lookups",
            keyColumn: "Id",
            keyValue: 10L);

        migrationBuilder.DeleteData(
            table: "Lookups",
            keyColumn: "Id",
            keyValue: 11L);

        migrationBuilder.DeleteData(
            table: "Lookups",
            keyColumn: "Id",
            keyValue: 12L);

        migrationBuilder.DeleteData(
            table: "Lookups",
            keyColumn: "Id",
            keyValue: 13L);

        migrationBuilder.DeleteData(
            table: "Lookups",
            keyColumn: "Id",
            keyValue: 14L);

        migrationBuilder.DeleteData(
            table: "Lookups",
            keyColumn: "Id",
            keyValue: 15L);

        migrationBuilder.DeleteData(
            table: "Lookups",
            keyColumn: "Id",
            keyValue: 16L);
    }
}
