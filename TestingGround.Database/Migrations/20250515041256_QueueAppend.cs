using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestingGround.Database.Migrations
{
    /// <inheritdoc />
    public partial class QueueAppend : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AttendantId",
                table: "QCoreQueue",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "QCoreQueue",
                type: "nvarchar(13)",
                maxLength: 13,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "QueueDataId",
                table: "QCoreQueue",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_QCoreQueue_AttendantId",
                table: "QCoreQueue",
                column: "AttendantId");

            migrationBuilder.CreateIndex(
                name: "IX_QCoreQueue_QueueDataId",
                table: "QCoreQueue",
                column: "QueueDataId");

            migrationBuilder.AddForeignKey(
                name: "FK_QCoreQueue_QCoreQueue_QueueDataId",
                table: "QCoreQueue",
                column: "QueueDataId",
                principalTable: "QCoreQueue",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Queue_Attendant",
                table: "QCoreQueue",
                column: "AttendantId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_QCoreQueue_QCoreQueue_QueueDataId",
                table: "QCoreQueue");

            migrationBuilder.DropForeignKey(
                name: "FK_Queue_Attendant",
                table: "QCoreQueue");

            migrationBuilder.DropIndex(
                name: "IX_QCoreQueue_AttendantId",
                table: "QCoreQueue");

            migrationBuilder.DropIndex(
                name: "IX_QCoreQueue_QueueDataId",
                table: "QCoreQueue");

            migrationBuilder.DropColumn(
                name: "AttendantId",
                table: "QCoreQueue");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "QCoreQueue");

            migrationBuilder.DropColumn(
                name: "QueueDataId",
                table: "QCoreQueue");
        }
    }
}
