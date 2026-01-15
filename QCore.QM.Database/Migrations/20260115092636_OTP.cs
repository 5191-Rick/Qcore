using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCore.QM.Database.Migrations
{
    /// <inheritdoc />
    public partial class OTP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OtpPurpose",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(1024)", maxLength: 1024, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OtpPurpose", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "OTPs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Guid = table.Column<Guid>(type: "char(36)", nullable: false, defaultValueSql: "uuid()", collation: "ascii_general_ci"),
                    CreateTimestampUTC = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    SuccessTimestampUTC = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    ExpiryTimestampUTC = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Contact = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Prefix = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Value = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Tries = table.Column<int>(type: "int", nullable: false),
                    IsSuccessful = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsInvalidated = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    InvalidatedTimestampUTC = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    OtpPurposeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OTPs", x => x.Id);
                    table.UniqueConstraint("AK_OTPs_Guid", x => x.Guid);
                    table.ForeignKey(
                        name: "FK_OTP_OtpType",
                        column: x => x.OtpPurposeId,
                        principalTable: "OtpPurpose",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "AuditTypes",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[] { 8, "Input is used to verify against the server (Beware Sensitive Info!) ", "Verify" });

            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "Description", "IsAccessibleInPortal", "Name" },
                values: new object[] { 8, "Appointment module. For recordings audits on an Appoinment level. ", false, "Display" });

            migrationBuilder.InsertData(
                table: "OtpPurpose",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[] { 1, "OTP is used to validate phone/email for the purpose of managing appointments.", "Appointment" });

            migrationBuilder.CreateIndex(
                name: "IX_OTPs_OtpPurposeId",
                table: "OTPs",
                column: "OtpPurposeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OTPs");

            migrationBuilder.DropTable(
                name: "OtpPurpose");

            migrationBuilder.DeleteData(
                table: "AuditTypes",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 8);
        }
    }
}
