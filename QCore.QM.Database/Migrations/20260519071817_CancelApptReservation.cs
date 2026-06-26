using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCore.QM.Database.Migrations
{
    /// <inheritdoc />
    public partial class CancelApptReservation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CanceledTimestampUTC",
                table: "AppointmentReservations",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCanceled",
                table: "AppointmentReservations",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedTimeUTC",
                value: new DateTime(2026, 5, 19, 7, 18, 16, 63, DateTimeKind.Utc).AddTicks(155));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanceledTimestampUTC",
                table: "AppointmentReservations");

            migrationBuilder.DropColumn(
                name: "IsCanceled",
                table: "AppointmentReservations");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedTimeUTC",
                value: new DateTime(2026, 5, 19, 6, 1, 39, 428, DateTimeKind.Utc).AddTicks(7828));
        }
    }
}
