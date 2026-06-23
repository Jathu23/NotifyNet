using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NotifyNet.EFCore.Migrations
{
    /// <inheritdoc />
    public partial class AddChannelStrategyUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NotifyNet_ChannelStrategies_TenantId_NotificationType",
                table: "NotifyNet_ChannelStrategies");

            migrationBuilder.CreateIndex(
                name: "UX_NotifyNet_ChannelStrategies_TenantType",
                table: "NotifyNet_ChannelStrategies",
                columns: new[] { "TenantId", "NotificationType", "Channel" },
                unique: true,
                filter: "[TenantId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_NotifyNet_ChannelStrategies_TenantType",
                table: "NotifyNet_ChannelStrategies");

            migrationBuilder.CreateIndex(
                name: "IX_NotifyNet_ChannelStrategies_TenantId_NotificationType",
                table: "NotifyNet_ChannelStrategies",
                columns: new[] { "TenantId", "NotificationType" });
        }
    }
}
