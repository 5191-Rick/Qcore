using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QCore.QM.Database.Migrations
{
    /// <inheritdoc />
    public partial class Audit_CreationData_ModificationData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AuditTypes",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 6, "Input that is used to create the resource in the database (Beware Sensitive Info!). ", "Creation Data" },
                    { 7, "Input that is used to modify a resource in the database (Beware Sensitive Info!) ", "Modification Data" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AuditTypes",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AuditTypes",
                keyColumn: "Id",
                keyValue: 7);
        }
    }
}
