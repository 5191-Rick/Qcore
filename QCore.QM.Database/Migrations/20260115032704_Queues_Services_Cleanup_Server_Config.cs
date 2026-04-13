using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCore.QM.Database.Migrations
{
    /// <inheritdoc />
    public partial class Queues_Services_Cleanup_Server_Config : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "ServerConfigs",
                type: "varchar(1024)",
                maxLength: 1024,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(256)",
                oldMaxLength: 256)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "QueueStatusType",
                type: "varchar(1024)",
                maxLength: 1024,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(256)",
                oldMaxLength: 256,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "ServerConfigs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Value" },
                values: new object[] { "24H Clock Time at which queues are archived daily. Should fall after midnight to allow checks to archive all queues outside of current day.", "00:05" });

            migrationBuilder.InsertData(
                table: "ServerConfigs",
                columns: new[] { "Id", "Description", "Name", "Value" },
                values: new object[] { 2, "24H Clock Time at which queues are archived daily. Should fall before midnight to ensure any ongoing queue ends within the day.", "End Outstanding Queues Time", "23:55" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ServerConfigs",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "ServerConfigs",
                type: "varchar(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(1024)",
                oldMaxLength: 1024)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "QueueStatusType",
                type: "varchar(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(1024)",
                oldMaxLength: 1024,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "ServerConfigs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Value" },
                values: new object[] { "24H Clock Time at which queues are archived daily. Should fall before midnight to ensure any ongoing queue ends within the day.", "23:55" });
        }
    }
}
