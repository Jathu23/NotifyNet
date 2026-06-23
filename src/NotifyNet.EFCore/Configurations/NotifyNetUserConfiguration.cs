using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NotifyNet.EFCore.Entities;

namespace NotifyNet.EFCore.Configurations;

internal sealed class NotifyNetUserConfiguration : IEntityTypeConfiguration<NotifyNetUser>
{
    public void Configure(EntityTypeBuilder<NotifyNetUser> builder)
    {
        builder.ToTable("NotifyNet_Users");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.UserId)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(u => u.DisplayName)
               .HasMaxLength(300);

        // UserId is globally unique — same user can't be registered twice
        builder.HasIndex(u => u.UserId)
               .IsUnique()
               .HasDatabaseName("IX_NotifyNet_Users_UserId");

        builder.HasMany(u => u.Contacts)
               .WithOne(c => c.User)
               .HasForeignKey(c => c.UserId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
