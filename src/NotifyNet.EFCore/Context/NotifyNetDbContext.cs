using Microsoft.EntityFrameworkCore;
using NotifyNet.EFCore.Configurations;
using NotifyNet.EFCore.Entities;

namespace NotifyNet.EFCore.Context;

public class NotifyNetDbContext : DbContext
{
    public NotifyNetDbContext(DbContextOptions<NotifyNetDbContext> options)
        : base(options) { }

    public DbSet<NotifyNetTemplate>        Templates         { get; set; }
    public DbSet<NotifyNetChannelStrategy> ChannelStrategies { get; set; }
    public DbSet<NotifyNetTenantConfig>    TenantConfigs     { get; set; }
    public DbSet<NotifyNetLog>             Logs              { get; set; }
    public DbSet<NotifyNetSubscription>        Subscriptions        { get; set; }
    public DbSet<NotifyNetUser>                Users                { get; set; }
    public DbSet<NotifyNetUserContact>         UserContacts         { get; set; }
    public DbSet<NotifyNetInAppNotification>   InAppNotifications   { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new NotifyNetTemplateConfiguration());
        modelBuilder.ApplyConfiguration(new NotifyNetChannelStrategyConfiguration());
        modelBuilder.ApplyConfiguration(new NotifyNetTenantConfigConfiguration());
        modelBuilder.ApplyConfiguration(new NotifyNetLogConfiguration());
        modelBuilder.ApplyConfiguration(new NotifyNetSubscriptionConfiguration());
        modelBuilder.ApplyConfiguration(new NotifyNetUserConfiguration());
        modelBuilder.ApplyConfiguration(new NotifyNetUserContactConfiguration());
        modelBuilder.ApplyConfiguration(new NotifyNetInAppNotificationConfiguration());
    }
}
