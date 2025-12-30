using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCore.QM.Database.Migrations
{
    /// <inheritdoc />
    public partial class User_Deleted_Unique_Name_Fix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UserNameIndex",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "ServerConfigs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Value" },
                values: new object[] { "24H Clock Time at which queues are archived daily. Should fall before midnight to ensure any ongoing queue ends within the day.", "23:55" });

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "Users",
                column: "NormalizedUserName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UserNameIndex",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "ServerConfigs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Value" },
                values: new object[] { "24H Clock Time at which queues are archived daily", "00:05" });

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "Users",
                column: "NormalizedUserName",
                unique: true);
        }
    }
}
