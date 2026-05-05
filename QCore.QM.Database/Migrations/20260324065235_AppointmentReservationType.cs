using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QCore.QM.Database.Migrations
{
    /// <inheritdoc />
    public partial class AppointmentReservationType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropForeignKey(
                name: "FK_AppointmentReservation_Appointment",
                table: "AppointmentReservations");

            migrationBuilder.DropIndex(
                name: "IX_AppointmentReservations_AppointmentId",
                table: "AppointmentReservations");

            migrationBuilder.AddColumn<int>(
                name: "AppointmentReservationTypeId",
                table: "AppointmentReservations",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateTable(
                name: "AppointmentReservationType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(1024)", maxLength: 1024, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppointmentReservationType", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "AppointmentReservationType",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Appointment slot is reserved for the purpose of creating a new appointment.", "Create" },
                    { 2, "Appointment slot is reserved for the purpose of editing the details of an extisting appointment. ", "Edit" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentReservations_AppointmentId",
                table: "AppointmentReservations",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentReservations_AppointmentReservationTypeId",
                table: "AppointmentReservations",
                column: "AppointmentReservationTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_AppointmentReservation_Appointment",
                table: "AppointmentReservations",
                column: "AppointmentId",
                principalTable: "Appointments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AppointmentReservation_AppointmentReservationType",
                table: "AppointmentReservations",
                column: "AppointmentReservationTypeId",
                principalTable: "AppointmentReservationType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppointmentReservation_Appointment",
                table: "AppointmentReservations");

            migrationBuilder.DropForeignKey(
                name: "FK_AppointmentReservation_AppointmentReservationType",
                table: "AppointmentReservations");

            migrationBuilder.DropTable( 
                name: "AppointmentReservationType");

            migrationBuilder.DropIndex(
                name: "IX_AppointmentReservations_AppointmentId",
                table: "AppointmentReservations");

            migrationBuilder.DropIndex(
                name: "IX_AppointmentReservations_AppointmentReservationTypeId",
                table: "AppointmentReservations");

            migrationBuilder.DropColumn(
                name: "AppointmentReservationTypeId",
                table: "AppointmentReservations");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentReservations_AppointmentId",
                table: "AppointmentReservations",
                column: "AppointmentId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AppointmentReservation_Appointment",
                table: "AppointmentReservations",
                column: "AppointmentId",
                principalTable: "Appointments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
