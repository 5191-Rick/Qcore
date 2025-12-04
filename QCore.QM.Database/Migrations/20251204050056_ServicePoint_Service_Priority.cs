using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCore.QM.Database.Migrations
{
    /// <inheritdoc />
    public partial class ServicePoint_Service_Priority : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServicePointServiceMapping_ServicePoints_ServicePointsId",
                table: "ServicePointServiceMapping");

            migrationBuilder.DropForeignKey(
                name: "FK_ServicePointServiceMapping_Services_ServicesId",
                table: "ServicePointServiceMapping");

            migrationBuilder.RenameColumn(
                name: "ServicesId",
                table: "ServicePointServiceMapping",
                newName: "ServiceId");

            migrationBuilder.RenameColumn(
                name: "ServicePointsId",
                table: "ServicePointServiceMapping",
                newName: "ServicePointId");

            migrationBuilder.RenameIndex(
                name: "IX_ServicePointServiceMapping_ServicesId",
                table: "ServicePointServiceMapping",
                newName: "IX_ServicePointServiceMapping_ServicePointId");

            migrationBuilder.AddColumn<int>(
                name: "Priority",
                table: "ServicePointServiceMapping",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_ServicePointServiceMapping_ServicePoints_ServicePointId",
                table: "ServicePointServiceMapping",
                column: "ServicePointId",
                principalTable: "ServicePoints",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ServicePointServiceMapping_Services_ServiceId",
                table: "ServicePointServiceMapping",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServicePointServiceMapping_ServicePoints_ServicePointId",
                table: "ServicePointServiceMapping");

            migrationBuilder.DropForeignKey(
                name: "FK_ServicePointServiceMapping_Services_ServiceId",
                table: "ServicePointServiceMapping");

            migrationBuilder.DropColumn(
                name: "Priority",
                table: "ServicePointServiceMapping");

            migrationBuilder.RenameColumn(
                name: "ServicePointId",
                table: "ServicePointServiceMapping",
                newName: "ServicePointId");

            migrationBuilder.RenameColumn(
                name: "ServiceId",
                table: "ServicePointServiceMapping",
                newName: "ServicesId");

            migrationBuilder.RenameIndex(
                name: "IX_ServicePointServiceMapping_ServicePointId",
                table: "ServicePointServiceMapping",
                newName: "IX_ServicePointServiceMapping_ServicesId");

            migrationBuilder.AddForeignKey(
                name: "FK_ServicePointServiceMapping_ServicePoints_ServicePointsId",
                table: "ServicePointServiceMapping",
                column: "ServicePointsId",
                principalTable: "ServicePoints",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ServicePointServiceMapping_Services_ServicesId",
                table: "ServicePointServiceMapping",
                column: "ServicesId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
