using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCore.QM.Database.Migrations
{
    /// <inheritdoc />
    public partial class Fix_Appt_Setting_Tuesday : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FilterTuedays",
                table: "AppointmentSettings",
                newName: "FilterTuesdays");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FilterTuesdays",
                table: "AppointmentSettings",
                newName: "FilterTuedays");
        }
    }
}
