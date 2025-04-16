using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCore.Migrations
{
    /// <inheritdoc />
    public partial class UtcDateTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ServingTime",
                table: "Queue",
                newName: "ServingTimeUTC");

            migrationBuilder.RenameColumn(
                name: "EndTime",
                table: "Queue",
                newName: "EndTimeUTC");

            migrationBuilder.RenameColumn(
                name: "CreateTime",
                table: "Queue",
                newName: "CreateTimeUTC");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ServingTimeUTC",
                table: "Queue",
                newName: "ServingTime");

            migrationBuilder.RenameColumn(
                name: "EndTimeUTC",
                table: "Queue",
                newName: "EndTime");

            migrationBuilder.RenameColumn(
                name: "CreateTimeUTC",
                table: "Queue",
                newName: "CreateTime");
        }
    }
}
