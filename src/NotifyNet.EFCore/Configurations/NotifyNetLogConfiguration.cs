using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NotifyNet.EFCore.Entities;

namespace NotifyNet.EFCore.Configurations;

internal class NotifyNetLogConfiguration : IEntityTypeConfiguration<NotifyNetLog>
{
    public void Configure(EntityTypeBuilder<NotifyNetLog> builder)
    {
        builder.ToTable("NotifyNet_Logs");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.JobId).HasMaxLength(100);
        builder.Property(x => x.TenantId).HasMaxLength(200);
        builder.Property(x => x.ReceiverId).HasMaxLength(200);
        builder.Property(x => x.IdempotencyKey).HasMaxLength(200);
        builder.Property(x => x.RetryCount).HasDefaultValue(0);

        builder.HasIndex(x => new { x.TenantId, x.Status, x.CreatedAt });
        builder.HasIndex(x => new { x.ReceiverId, x.CreatedAt });
        // IdempotencyKey index — fast lookup for duplicate check
        builder.HasIndex(x => new { x.IdempotencyKey, x.Channel })
               .HasFilter("[IdempotencyKey] IS NOT NULL")
               .HasDatabaseName("IX_NotifyNet_Logs_IdempotencyKey_Channel");
    }
}
