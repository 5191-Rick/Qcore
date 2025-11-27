using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QCore.QM.Database.Migrations
{
    /// <inheritdoc />
    public partial class Audits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "KioskAuditSequence");

            migrationBuilder.CreateSequence(
                name: "WebAuditSequence");

            migrationBuilder.CreateTable(
                name: "AuditTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KioskTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KioskTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Modules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modules", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KioskAudits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [KioskAuditSequence]"),
                    KioskId = table.Column<int>(type: "int", nullable: false),
                    KioskTypeId = table.Column<int>(type: "int", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    TimestampUTC = table.Column<DateTime>(type: "datetime", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    AuditTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KioskAudits", x => x.Id);
                    table.UniqueConstraint("AK_KioskAudits_Guid", x => x.Guid);
                    table.ForeignKey(
                        name: "FK_KioskAudit_AuditType",
                        column: x => x.AuditTypeId,
                        principalTable: "AuditTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_KioskAudit_Kiosk",
                        column: x => x.KioskId,
                        principalTable: "Kiosks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_KioskAudit_KioskType",
                        column: x => x.KioskTypeId,
                        principalTable: "KioskTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WebAudits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [WebAuditSequence]"),
                    ModuleId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    TimestampUTC = table.Column<DateTime>(type: "datetime", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    AuditTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebAudits", x => x.Id);
                    table.UniqueConstraint("AK_WebAudits_Guid", x => x.Guid);
                    table.ForeignKey(
                        name: "FK_WebAudit_AuditType",
                        column: x => x.AuditTypeId,
                        principalTable: "AuditTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WebAudit_Module",
                        column: x => x.ModuleId,
                        principalTable: "Modules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WebAudit_User",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AuditTypes",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "When the user login to the system.", "Login" },
                    { 2, "When the user access data of some kind, with no modification. ", "Access" },
                    { 3, "When the user create a new resource that is added to the database. ", "Create" },
                    { 4, "When the user modify an existing resource that is in the database. ", "Modify" },
                    { 5, "When the user delete a resource in the database. ", "Delete" }
                });

            migrationBuilder.InsertData(
                table: "KioskTypes",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Physical kiosk which is setup onsite.", "Physical Kiosk" },
                    { 2, "Online kiosk that users can access via their browser. ", "Online Kiosk" },
                    { 3, "Kiosk that is hosted on Android Machines, NOT the ones accessible via phone. Typically a V8 machine. ", "Android Machine Kiosk" }
                });

            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Not a module per say. This records when users login to the system.", "Login" },
                    { 2, "Service point module. For users to be able to view, call, and end queues. ", "Service Point" },
                    { 3, "Configuration module. For users to be able to view, add, edit and delete configurations relevant to the system. ", "Configuration" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_KioskAudits_AuditTypeId",
                table: "KioskAudits",
                column: "AuditTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_KioskAudits_KioskId",
                table: "KioskAudits",
                column: "KioskId");

            migrationBuilder.CreateIndex(
                name: "IX_KioskAudits_KioskTypeId",
                table: "KioskAudits",
                column: "KioskTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_WebAudits_AuditTypeId",
                table: "WebAudits",
                column: "AuditTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_WebAudits_ModuleId",
                table: "WebAudits",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_WebAudits_UserId",
                table: "WebAudits",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KioskAudits");

            migrationBuilder.DropTable(
                name: "WebAudits");

            migrationBuilder.DropTable(
                name: "KioskTypes");

            migrationBuilder.DropTable(
                name: "AuditTypes");

            migrationBuilder.DropTable(
                name: "Modules");

            migrationBuilder.DropSequence(
                name: "KioskAuditSequence");

            migrationBuilder.DropSequence(
                name: "WebAuditSequence");
        }
    }
}
