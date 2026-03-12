using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCore.QM.Database.Migrations
{
    /// <inheritdoc />
    public partial class Appointment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Guid = table.Column<Guid>(type: "char(36)", nullable: false, defaultValueSql: "uuid()", collation: "ascii_general_ci"),
                    ClientContact = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ServiceId = table.Column<int>(type: "int", nullable: false),
                    TimeslotUTC = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    CreateTimestampUTC = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    IsCheckedIn = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CheckinTimestampUTC = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    IsCanceled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CanceledTimestampUTC = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Id);
                    table.UniqueConstraint("AK_Appointments_Guid", x => x.Guid);
                    table.ForeignKey(
                        name: "FK_Appointment_Service",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AppointmentSettings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    StartTimeSG = table.Column<TimeOnly>(type: "time", nullable: true),
                    IntervalMins = table.Column<int>(type: "int", nullable: true),
                    TimeslotNumber = table.Column<int>(type: "int", nullable: true),
                    AppointmentPerSlot = table.Column<int>(type: "int", nullable: true),
                    AvailableDaysAhead = table.Column<int>(type: "int", nullable: true),
                    BlockOutDays = table.Column<int>(type: "int", nullable: true),
                    EarlyThresholdMins = table.Column<int>(type: "int", nullable: true),
                    LateThresholdMins = table.Column<int>(type: "int", nullable: true),
                    FilterMondays = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    FilterTuedays = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    FilterWednesdays = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    FilterThurdays = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    FilterFridays = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    FilterSaturdays = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    FilterSundays = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    IsGlobalSetting = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ServiceId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppointmentSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppointmentSettings_Service",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "AppointmentSettings",
                columns: new[] { "Id", "AppointmentPerSlot", "AvailableDaysAhead", "BlockOutDays", "EarlyThresholdMins", "FilterFridays", "FilterMondays", "FilterSaturdays", "FilterSundays", "FilterThurdays", "FilterTuedays", "FilterWednesdays", "IntervalMins", "IsGlobalSetting", "LateThresholdMins", "ServiceId", "StartTimeSG", "TimeslotNumber" },
                values: new object[] { 1L, 2, 14, 1, 30, false, false, true, true, false, false, false, 60, true, 60, null, new TimeOnly(8, 30, 0), 10 });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_ServiceId",
                table: "Appointments",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentSettings_ServiceId",
                table: "AppointmentSettings",
                column: "ServiceId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "AppointmentSettings");
        }
    }
}
