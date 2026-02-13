using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCore.QM.Database.Migrations
{
    /// <inheritdoc />
    public partial class Queue_Appointment_Mapping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsFromAppointment",
                table: "Queues");

            migrationBuilder.AddColumn<long>(
                name: "AppointmentId",
                table: "Queues",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Queues_AppointmentId",
                table: "Queues",
                column: "AppointmentId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Queue_Appointment",
                table: "Queues",
                column: "AppointmentId",
                principalTable: "Appointments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Queue_Appointment",
                table: "Queues");

            migrationBuilder.DropIndex(
                name: "IX_Queues_AppointmentId",
                table: "Queues");

            migrationBuilder.DropColumn(
                name: "AppointmentId",
                table: "Queues");

            migrationBuilder.AddColumn<bool>(
                name: "IsFromAppointment",
                table: "Queues",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }
    }
}
