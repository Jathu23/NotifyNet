using global::Hangfire;
using global::Hangfire.SqlServer;
using Microsoft.Extensions.DependencyInjection;
using NotifyNet.Abstractions;

namespace NotifyNet.Hangfire;

public static class DependencyInjection
{
    /// <summary>
    /// Registers Hangfire with SQL Server storage and NotifyNet scheduler.
    /// Queues: "critical", "default", "low" — mapped from NotificationPriority.
    /// </summary>
    public static IServiceCollection UseHangfire(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(connectionString, new SqlServerStorageOptions
            {
                CommandBatchMaxTimeout       = TimeSpan.FromMinutes(5),
                SlidingInvisibilityTimeout   = TimeSpan.FromMinutes(5),
                QueuePollInterval            = TimeSpan.Zero,
                UseRecommendedIsolationLevel = true,
                DisableGlobalLocks           = true
            }));

        // Hangfire server — processes all 3 priority queues
        services.AddHangfireServer(opt =>
        {
            opt.Queues = ["critical", "default", "low"];
        });

        // Register scheduler — replaces no-op if none registered
        services.AddScoped<IBackgroundJobClient>(_ => new BackgroundJobClient());
        services.AddScoped<INotificationScheduler, HangfireScheduler>();
        services.AddScoped<INotifyNetScheduledJobService, HangfireScheduledJobService>();

        return services;
    }
}
