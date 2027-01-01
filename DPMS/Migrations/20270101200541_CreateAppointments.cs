using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DPMS.Migrations;

/// <inheritdoc />
public partial class _20270101200541_CreateAppointments : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Appointments",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PatientId = table.Column<long>(type: "bigint", nullable: false),
                DentistId = table.Column<long>(type: "bigint", nullable: false),
                AppointmentStatusId = table.Column<long>(type: "bigint", nullable: false),
                StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Appointments", x => x.Id);
                table.ForeignKey(
                    name: "FK_Appointments_Dentists_DentistId",
                    column: x => x.DentistId,
                    principalTable: "Dentists",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Appointments_Lookups_AppointmentStatusId",
                    column: x => x.AppointmentStatusId,
                    principalTable: "Lookups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Appointments_Patients_PatientId",
                    column: x => x.PatientId,
                    principalTable: "Patients",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Appointments_AppointmentStatusId",
            table: "Appointments",
            column: "AppointmentStatusId");

        migrationBuilder.CreateIndex(
            name: "IX_Appointments_DentistId_StartDate_EndDate",
            table: "Appointments",
            columns: new[] { "DentistId", "StartDate", "EndDate" });

        migrationBuilder.CreateIndex(
            name: "IX_Appointments_PatientId_StartDate_EndDate",
            table: "Appointments",
            columns: new[] { "PatientId", "StartDate", "EndDate" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Appointments");
    }
}
