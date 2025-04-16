using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QCore.Migrations
{
    /// <inheritdoc />
    public partial class CreateNewMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "QueueStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__QueueSta__9F3A410635C824A2", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Queue",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QueueNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    ServingTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    PrevQueueId = table.Column<long>(type: "bigint", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Queue", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Queue_PrevQueue",
                        column: x => x.PrevQueueId,
                        principalTable: "Queue",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Queue_Status",
                        column: x => x.StatusId,
                        principalTable: "QueueStatus",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "QueueStatus",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Customer is waiting", "Waiting" },
                    { 2, "Customer is being served", "Serving" },
                    { 3, "Service is completed", "Done" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Queue_PrevQueueId",
                table: "Queue",
                column: "PrevQueueId");

            migrationBuilder.CreateIndex(
                name: "IX_Queue_StatusId",
                table: "Queue",
                column: "StatusId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Queue");

            migrationBuilder.DropTable(
                name: "QueueStatus");
        }
    }
}
