using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NotifyNet.EFCore.Entities;

namespace NotifyNet.EFCore.Configurations;

internal class NotifyNetTemplateConfiguration : IEntityTypeConfiguration<NotifyNetTemplate>
{
    public void Configure(EntityTypeBuilder<NotifyNetTemplate> builder)
    {
        builder.ToTable("NotifyNet_Templates");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.TenantId).HasMaxLength(200);
        builder.Property(x => x.Subject).HasMaxLength(500);
        builder.Property(x => x.Body).IsRequired();
        builder.Property(x => x.Language).HasMaxLength(10).HasDefaultValue("en");
        builder.Property(x => x.IsActive).HasDefaultValue(true);

        builder.HasIndex(x => new { x.TenantId, x.NotificationType, x.Channel, x.Language });
    }
}
