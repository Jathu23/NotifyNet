using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NotifyNet.EFCore.Entities;

namespace NotifyNet.EFCore.Configurations;

internal sealed class NotifyNetUserContactConfiguration : IEntityTypeConfiguration<NotifyNetUserContact>
{
    public void Configure(EntityTypeBuilder<NotifyNetUserContact> builder)
    {
        builder.ToTable("NotifyNet_UserContacts");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Value)
               .IsRequired()
               .HasMaxLength(500);

        builder.HasIndex(c => new { c.UserId, c.ContactType })
               .HasDatabaseName("IX_NotifyNet_UserContacts_UserId_ContactType");
    }
}
