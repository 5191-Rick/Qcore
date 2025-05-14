using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestingGround.Database.Migrations
{
    /// <inheritdoc />
    public partial class RenameQueueCore : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropUniqueConstraint(
                name: "AK_Queue_Guid",
                table: "Queue");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Queue",
                table: "Queue");

            migrationBuilder.RenameTable(
                name: "QueueStatus",
                newName: "QCoreQueueStatus");

            migrationBuilder.RenameTable(
                name: "Queue",
                newName: "QCoreQueue");

            migrationBuilder.RenameIndex(
                name: "IX_Queue_StatusId",
                table: "QCoreQueue",
                newName: "IX_QCoreQueue_StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Queue_PrevQueueId",
                table: "QCoreQueue",
                newName: "IX_QCoreQueue_PrevQueueId");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_QCoreQueue_Guid",
                table: "QCoreQueue",
                column: "Guid");

            migrationBuilder.AddPrimaryKey(
                name: "PK_QCoreQueue",
                table: "QCoreQueue",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropUniqueConstraint(
                name: "AK_QCoreQueue_Guid",
                table: "QCoreQueue");

            migrationBuilder.DropPrimaryKey(
                name: "PK_QCoreQueue",
                table: "QCoreQueue");

            migrationBuilder.RenameTable(
                name: "QCoreQueueStatus",
                newName: "QueueStatus");

            migrationBuilder.RenameTable(
                name: "QCoreQueue",
                newName: "Queue");

            migrationBuilder.RenameIndex(
                name: "IX_QCoreQueue_StatusId",
                table: "Queue",
                newName: "IX_Queue_StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_QCoreQueue_PrevQueueId",
                table: "Queue",
                newName: "IX_Queue_PrevQueueId");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Queue_Guid",
                table: "Queue",
                column: "Guid");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Queue",
                table: "Queue",
                column: "Id");
        }
    }
}
