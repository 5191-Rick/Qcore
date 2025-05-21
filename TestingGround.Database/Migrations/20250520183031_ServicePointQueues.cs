using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TestingGround.Database.Migrations
{
    /// <inheritdoc />
    public partial class ServicePointQueues : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServicePoint_ServingQueue",
                table: "QCoreServicePoint");

            migrationBuilder.DropIndex(
                name: "IX_QCoreServicePoint_ServingQueueId",
                table: "QCoreServicePoint");

            migrationBuilder.DropColumn(
                name: "ServingQueueId",
                table: "QCoreServicePoint");

            migrationBuilder.AddColumn<int>(
                name: "ServicePointId",
                table: "QCoreQueue",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "QCoreQueueStatus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Queue is completed", "Ended" });

            migrationBuilder.InsertData(
                table: "QCoreQueueStatus",
                columns: new[] { "Id", "Description", "IsDeleted", "Name" },
                values: new object[,]
                {
                    { 4, "Queue is missed", false, "Missed" },
                    { 5, "Queue is stored to be called again later", false, "Stored" },
                    { 6, "Service is transferred to another service", false, "Transferred" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_QCoreQueue_ServicePointId",
                table: "QCoreQueue",
                column: "ServicePointId");

            migrationBuilder.AddForeignKey(
                name: "FK_Queue_ServicePoint",
                table: "QCoreQueue",
                column: "ServicePointId",
                principalTable: "QCoreServicePoint",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Queue_ServicePoint",
                table: "QCoreQueue");

            migrationBuilder.DropIndex(
                name: "IX_QCoreQueue_ServicePointId",
                table: "QCoreQueue");

            migrationBuilder.DeleteData(
                table: "QCoreQueueStatus",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "QCoreQueueStatus",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "QCoreQueueStatus",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DropColumn(
                name: "ServicePointId",
                table: "QCoreQueue");

            migrationBuilder.AddColumn<long>(
                name: "ServingQueueId",
                table: "QCoreServicePoint",
                type: "bigint",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "QCoreQueueStatus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Service is completed", "Done" });

            migrationBuilder.CreateIndex(
                name: "IX_QCoreServicePoint_ServingQueueId",
                table: "QCoreServicePoint",
                column: "ServingQueueId");

            migrationBuilder.AddForeignKey(
                name: "FK_ServicePoint_ServingQueue",
                table: "QCoreServicePoint",
                column: "ServingQueueId",
                principalTable: "QCoreQueue",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
