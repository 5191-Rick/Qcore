using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TestingGround.Database.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "QCoreKiosk",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QCoreKiosk", x => x.Id);
                    table.UniqueConstraint("AK_QCoreKiosk_Guid", x => x.Guid);
                });

            migrationBuilder.CreateTable(
                name: "QCoreQueueStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QCoreQueueStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QCoreService",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    QueuePrefix = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    QueueStartRange = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    QueueEndRange = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    GeneratedQueueNumber = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QCoreService", x => x.Id);
                    table.UniqueConstraint("AK_QCoreService_Guid", x => x.Guid);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                    table.UniqueConstraint("AK_Roles_Guid", x => x.Guid);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedTimeUTC = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GetUtcDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.UniqueConstraint("AK_Users_Guid", x => x.Guid);
                });

            migrationBuilder.CreateTable(
                name: "QCoreKioskServiceMapping",
                columns: table => new
                {
                    KiosksId = table.Column<int>(type: "int", nullable: false),
                    ServicesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QCoreKioskServiceMapping", x => new { x.KiosksId, x.ServicesId });
                    table.ForeignKey(
                        name: "FK_QCoreKioskServiceMapping_QCoreKiosk_KiosksId",
                        column: x => x.KiosksId,
                        principalTable: "QCoreKiosk",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QCoreKioskServiceMapping_QCoreService_ServicesId",
                        column: x => x.ServicesId,
                        principalTable: "QCoreService",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QCoreQueue",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    QueueNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreateTimeUTC = table.Column<DateTime>(type: "datetime", nullable: false),
                    ServingTimeUTC = table.Column<DateTime>(type: "datetime", nullable: true),
                    EndTimeUTC = table.Column<DateTime>(type: "datetime", nullable: true),
                    PrevQueueId = table.Column<long>(type: "bigint", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ServiceId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QCoreQueue", x => x.Id);
                    table.UniqueConstraint("AK_QCoreQueue_Guid", x => x.Guid);
                    table.ForeignKey(
                        name: "FK_Queue_PrevQueue",
                        column: x => x.PrevQueueId,
                        principalTable: "QCoreQueue",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Queue_Service",
                        column: x => x.ServiceId,
                        principalTable: "QCoreService",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Queue_Status",
                        column: x => x.StatusId,
                        principalTable: "QCoreQueueStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleClaims_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RoleUser",
                columns: table => new
                {
                    RolesId = table.Column<int>(type: "int", nullable: false),
                    UsersId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleUser", x => new { x.RolesId, x.UsersId });
                    table.ForeignKey(
                        name: "FK_RoleUser_Roles_RolesId",
                        column: x => x.RolesId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoleUser_Users_UsersId",
                        column: x => x.UsersId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserClaims_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_UserLogins_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserTokens",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_UserTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QCoreDisplay",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    QCoreQueueId = table.Column<long>(type: "bigint", nullable: true),
                    QCoreServiceId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QCoreDisplay", x => x.Id);
                    table.UniqueConstraint("AK_QCoreDisplay_Guid", x => x.Guid);
                    table.ForeignKey(
                        name: "FK_QCoreDisplay_QCoreQueue_QCoreQueueId",
                        column: x => x.QCoreQueueId,
                        principalTable: "QCoreQueue",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QCoreDisplay_QCoreService_QCoreServiceId",
                        column: x => x.QCoreServiceId,
                        principalTable: "QCoreService",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "QCoreServicePoint",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    ServingQueueId = table.Column<long>(type: "bigint", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QCoreServicePoint", x => x.Id);
                    table.UniqueConstraint("AK_QCoreServicePoint_Guid", x => x.Guid);
                    table.ForeignKey(
                        name: "FK_ServicePoint_ServingQueue",
                        column: x => x.ServingQueueId,
                        principalTable: "QCoreQueue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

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

            migrationBuilder.CreateTable(
                name: "QCoreDisplayServicePointMapping",
                columns: table => new
                {
                    DisplaysId = table.Column<int>(type: "int", nullable: false),
                    ServicePointsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QCoreDisplayServicePointMapping", x => new { x.DisplaysId, x.ServicePointsId });
                    table.ForeignKey(
                        name: "FK_QCoreDisplayServicePointMapping_QCoreDisplay_DisplaysId",
                        column: x => x.DisplaysId,
                        principalTable: "QCoreDisplay",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QCoreDisplayServicePointMapping_QCoreServicePoint_ServicePointsId",
                        column: x => x.ServicePointsId,
                        principalTable: "QCoreServicePoint",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QCoreServicePointServiceMapping",
                columns: table => new
                {
                    ServicePointsId = table.Column<int>(type: "int", nullable: false),
                    ServicesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QCoreServicePointServiceMapping", x => new { x.ServicePointsId, x.ServicesId });
                    table.ForeignKey(
                        name: "FK_QCoreServicePointServiceMapping_QCoreServicePoint_ServicePointsId",
                        column: x => x.ServicePointsId,
                        principalTable: "QCoreServicePoint",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QCoreServicePointServiceMapping_QCoreService_ServicesId",
                        column: x => x.ServicesId,
                        principalTable: "QCoreService",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "QCoreQueueStatus",
                columns: new[] { "Id", "Description", "IsDeleted", "Name" },
                values: new object[,]
                {
                    { 1, "Customer is waiting", false, "Waiting" },
                    { 2, "Customer is being served", false, "Serving" },
                    { 3, "Service is completed", false, "Done" },
                    { 101, "Custom Service Description 1", false, "Custom Service 1" },
                    { 102, "Custom Service Description 2", false, "Custom Service 2" },
                    { 103, "Custom Service Description 3", false, "Custom Service 3" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_QCoreDisplay_QCoreQueueId",
                table: "QCoreDisplay",
                column: "QCoreQueueId");

            migrationBuilder.CreateIndex(
                name: "IX_QCoreDisplay_QCoreServiceId",
                table: "QCoreDisplay",
                column: "QCoreServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_QCoreDisplayServicePointMapping_ServicePointsId",
                table: "QCoreDisplayServicePointMapping",
                column: "ServicePointsId");

            migrationBuilder.CreateIndex(
                name: "IX_QCoreKioskServiceMapping_ServicesId",
                table: "QCoreKioskServiceMapping",
                column: "ServicesId");

            migrationBuilder.CreateIndex(
                name: "IX_QCoreQueue_PrevQueueId",
                table: "QCoreQueue",
                column: "PrevQueueId");

            migrationBuilder.CreateIndex(
                name: "IX_QCoreQueue_ServiceId",
                table: "QCoreQueue",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_QCoreQueue_StatusId",
                table: "QCoreQueue",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_QCoreServicePoint_ServingQueueId",
                table: "QCoreServicePoint",
                column: "ServingQueueId");

            migrationBuilder.CreateIndex(
                name: "IX_QCoreServicePointServiceMapping_ServicesId",
                table: "QCoreServicePointServiceMapping",
                column: "ServicesId");

            migrationBuilder.CreateIndex(
                name: "IX_Queues_AttendantId",
                table: "Queues",
                column: "AttendantId");

            migrationBuilder.CreateIndex(
                name: "IX_Queues_QCoreQueueId",
                table: "Queues",
                column: "QCoreQueueId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleClaims_RoleId",
                table: "RoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "Roles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RoleUser_UsersId",
                table: "RoleUser",
                column: "UsersId");

            migrationBuilder.CreateIndex(
                name: "IX_UserClaims_UserId",
                table: "UserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLogins_UserId",
                table: "UserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "Users",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "Users",
                column: "NormalizedUserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QCoreDisplayServicePointMapping");

            migrationBuilder.DropTable(
                name: "QCoreKioskServiceMapping");

            migrationBuilder.DropTable(
                name: "QCoreServicePointServiceMapping");

            migrationBuilder.DropTable(
                name: "Queues");

            migrationBuilder.DropTable(
                name: "RoleClaims");

            migrationBuilder.DropTable(
                name: "RoleUser");

            migrationBuilder.DropTable(
                name: "UserClaims");

            migrationBuilder.DropTable(
                name: "UserLogins");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "UserTokens");

            migrationBuilder.DropTable(
                name: "QCoreDisplay");

            migrationBuilder.DropTable(
                name: "QCoreKiosk");

            migrationBuilder.DropTable(
                name: "QCoreServicePoint");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "QCoreQueue");

            migrationBuilder.DropTable(
                name: "QCoreService");

            migrationBuilder.DropTable(
                name: "QCoreQueueStatus");
        }
    }
}
