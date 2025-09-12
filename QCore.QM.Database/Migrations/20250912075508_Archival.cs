using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCore.QM.Database.Migrations
{
    /// <inheritdoc />
    public partial class Archival : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ArchivalTimeUTC",
                table: "Queues",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "Queues",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "ServerConfigs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServerConfigs", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "ServerConfigs",
                columns: new[] { "Id", "Description", "Name", "Value" },
                values: new object[] { 1, "24H Clock Time at which queues are archived daily", "Archiving Time", "00:05" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ServerConfigs");

            migrationBuilder.DropColumn(
                name: "ArchivalTimeUTC",
                table: "Queues");

            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "Queues");
        }
    }
}
