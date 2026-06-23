using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NotifyNet.EFCore.Entities;

namespace NotifyNet.EFCore.Configurations;

internal class NotifyNetInAppNotificationConfiguration : IEntityTypeConfiguration<NotifyNetInAppNotification>
{
    public void Configure(EntityTypeBuilder<NotifyNetInAppNotification> builder)
    {
        builder.ToTable("NotifyNet_InAppNotifications");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ReceiverId).HasMaxLength(200).IsRequired();
        builder.Property(x => x.TenantId).HasMaxLength(200);
        builder.Property(x => x.Title).HasMaxLength(500);
        builder.Property(x => x.Body).IsRequired();
        builder.Property(x => x.IsRead).HasDefaultValue(false);

        builder.HasIndex(x => new { x.ReceiverId, x.TenantId, x.IsRead });
    }
}
