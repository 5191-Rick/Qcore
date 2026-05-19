using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCore.QM.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddDefaultAdminUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedTimeUTC", "DisplayName", "Email", "EmailConfirmed", "Guid", "IsDeleted", "IsSuperAdmin", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { 1, 0, null, new DateTime(2026, 5, 19, 6, 1, 39, 428, DateTimeKind.Utc).AddTicks(7828), "admin", "admin@admin.com", true, new Guid("16dc0484-d497-11f0-802b-6432a8c5b727"), false, true, false, null, "ADMIN@ADMIN.COM", "ADMIN", "AQAAAAIAAYagAAAAEBM+HcnDK8Qlry1LFRJBopZ5GGcM0rsofrpSBiTV2ZTQdIQ3RFIUTVhRkexjtaBKug==", null, false, null, false, "admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
