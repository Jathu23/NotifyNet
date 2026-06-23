using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NotifyNet.EFCore.Entities;

namespace NotifyNet.EFCore.Configurations;

internal class NotifyNetTenantConfigConfiguration : IEntityTypeConfiguration<NotifyNetTenantConfig>
{
    public void Configure(EntityTypeBuilder<NotifyNetTenantConfig> builder)
    {
        builder.ToTable("NotifyNet_TenantConfigs");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.TenantId).HasMaxLength(200);
        builder.Property(x => x.ConfigJson).IsRequired();
        builder.Property(x => x.IsActive).HasDefaultValue(true);

        builder.HasIndex(x => new { x.TenantId, x.Channel });
    }
}
