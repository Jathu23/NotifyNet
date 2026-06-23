using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NotifyNet.EFCore.Entities;

namespace NotifyNet.EFCore.Configurations;

internal class NotifyNetSubscriptionConfiguration : IEntityTypeConfiguration<NotifyNetSubscription>
{
    public void Configure(EntityTypeBuilder<NotifyNetSubscription> builder)
    {
        builder.ToTable("NotifyNet_Subscriptions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ReceiverId).HasMaxLength(200).IsRequired();
        builder.Property(x => x.TenantId).HasMaxLength(200);
        builder.Property(x => x.IsOptedOut).HasDefaultValue(true);

        // Enforce one row per (receiver, tenant, type, channel) combination
        builder.HasIndex(x => new { x.ReceiverId, x.TenantId, x.NotificationType, x.Channel })
               .IsUnique();

        // Fast lookup for opt-out check
        builder.HasIndex(x => new { x.ReceiverId, x.TenantId });
    }
}
