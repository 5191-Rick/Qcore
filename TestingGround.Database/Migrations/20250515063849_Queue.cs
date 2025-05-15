using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestingGround.Database.Migrations
{
    /// <inheritdoc />
    public partial class Queue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Queues",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttendantId = table.Column<int>(type: "int", nullable: true),
                    QCoreQueueId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Queues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Queue_Attendant",
                        column: x => x.AttendantId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Queues_QCoreQueue_QCoreQueueId",
                        column: x => x.QCoreQueueId,
                        principalTable: "QCoreQueue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Queues_AttendantId",
                table: "Queues",
                column: "AttendantId");

            migrationBuilder.CreateIndex(
                name: "IX_Queues_QCoreQueueId",
                table: "Queues",
                column: "QCoreQueueId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Queues");
        }
    }
}
