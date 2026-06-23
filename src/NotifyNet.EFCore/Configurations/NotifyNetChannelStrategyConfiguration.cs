using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NotifyNet.EFCore.Entities;

namespace NotifyNet.EFCore.Configurations;

internal class NotifyNetChannelStrategyConfiguration : IEntityTypeConfiguration<NotifyNetChannelStrategy>
{
    public void Configure(EntityTypeBuilder<NotifyNetChannelStrategy> builder)
    {
        builder.ToTable("NotifyNet_ChannelStrategies");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.TenantId).HasMaxLength(200);
        builder.Property(x => x.IsEnabled).HasDefaultValue(true);

        builder.HasIndex(x => new { x.TenantId, x.NotificationType, x.Channel })
               .IsUnique()
               .HasDatabaseName("UX_NotifyNet_ChannelStrategies_TenantType");
    }
}
