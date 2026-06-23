using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NotifyNet.EFCore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NotifyNet_ChannelStrategies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NotificationType = table.Column<int>(type: "int", nullable: false),
                    Channel = table.Column<int>(type: "int", nullable: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Priority = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotifyNet_ChannelStrategies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotifyNet_Logs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IdempotencyKey = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TenantId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ReceiverId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NotificationType = table.Column<int>(type: "int", nullable: false),
                    Channel = table.Column<int>(type: "int", nullable: false),
                    Provider = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RetryCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotifyNet_Logs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotifyNet_Subscriptions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReceiverId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TenantId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NotificationType = table.Column<int>(type: "int", nullable: true),
                    Channel = table.Column<int>(type: "int", nullable: true),
                    IsOptedOut = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotifyNet_Subscriptions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotifyNet_Templates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NotificationType = table.Column<int>(type: "int", nullable: false),
                    Channel = table.Column<int>(type: "int", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Language = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, defaultValue: "en"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotifyNet_Templates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotifyNet_TenantConfigs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Channel = table.Column<int>(type: "int", nullable: false),
                    Provider = table.Column<int>(type: "int", nullable: false),
                    ConfigJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotifyNet_TenantConfigs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotifyNet_Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotifyNet_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotifyNet_UserContacts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContactType = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotifyNet_UserContacts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotifyNet_UserContacts_NotifyNet_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "NotifyNet_Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NotifyNet_ChannelStrategies_TenantId_NotificationType",
                table: "NotifyNet_ChannelStrategies",
                columns: new[] { "TenantId", "NotificationType" });

            migrationBuilder.CreateIndex(
                name: "IX_NotifyNet_Logs_IdempotencyKey_Channel",
                table: "NotifyNet_Logs",
                columns: new[] { "IdempotencyKey", "Channel" },
                filter: "[IdempotencyKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_NotifyNet_Logs_ReceiverId_CreatedAt",
                table: "NotifyNet_Logs",
                columns: new[] { "ReceiverId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_NotifyNet_Logs_TenantId_Status_CreatedAt",
                table: "NotifyNet_Logs",
                columns: new[] { "TenantId", "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_NotifyNet_Subscriptions_ReceiverId_TenantId",
                table: "NotifyNet_Subscriptions",
                columns: new[] { "ReceiverId", "TenantId" });

            migrationBuilder.CreateIndex(
                name: "IX_NotifyNet_Subscriptions_ReceiverId_TenantId_NotificationType_Channel",
                table: "NotifyNet_Subscriptions",
                columns: new[] { "ReceiverId", "TenantId", "NotificationType", "Channel" },
                unique: true,
                filter: "[TenantId] IS NOT NULL AND [NotificationType] IS NOT NULL AND [Channel] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_NotifyNet_Templates_TenantId_NotificationType_Channel_Language",
                table: "NotifyNet_Templates",
                columns: new[] { "TenantId", "NotificationType", "Channel", "Language" });

            migrationBuilder.CreateIndex(
                name: "IX_NotifyNet_TenantConfigs_TenantId_Channel",
                table: "NotifyNet_TenantConfigs",
                columns: new[] { "TenantId", "Channel" });

            migrationBuilder.CreateIndex(
                name: "IX_NotifyNet_UserContacts_UserId_ContactType",
                table: "NotifyNet_UserContacts",
                columns: new[] { "UserId", "ContactType" });

            migrationBuilder.CreateIndex(
                name: "IX_NotifyNet_Users_UserId",
                table: "NotifyNet_Users",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NotifyNet_ChannelStrategies");

            migrationBuilder.DropTable(
                name: "NotifyNet_Logs");

            migrationBuilder.DropTable(
                name: "NotifyNet_Subscriptions");

            migrationBuilder.DropTable(
                name: "NotifyNet_Templates");

            migrationBuilder.DropTable(
                name: "NotifyNet_TenantConfigs");

            migrationBuilder.DropTable(
                name: "NotifyNet_UserContacts");

            migrationBuilder.DropTable(
                name: "NotifyNet_Users");
        }
    }
}
