using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NotifyNet.Abstractions;
using NotifyNet.EFCore.Context;
using NotifyNet.EFCore.Services;

namespace NotifyNet.EFCore;

public static class DependencyInjection
{
    /// <summary>
    /// Registers NotifyNet EF Core persistence and execution engine.
    /// Call app.ApplyNotifyNetMigrations() in Program.cs to create the 5 NotifyNet_ tables.
    /// </summary>
    public static IServiceCollection UseEFCore(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<NotifyNetDbContext>(opt =>
            opt.UseSqlServer(connectionString,
                sql => sql.MigrationsHistoryTable("__NotifyNetMigrationsHistory")));

        // Management services
        services.AddScoped<INotifyNetTemplateService,     EFTemplateService>();
        services.AddScoped<INotifyNetStrategyService,     EFStrategyService>();
        services.AddScoped<INotifyNetConfigService,       EFConfigService>();
        services.AddScoped<INotifyNetLogService,          EFLogService>();
        services.AddScoped<INotifyNetSubscriptionService, EFSubscriptionService>();
        services.AddScoped<INotifyNetUserService,         EFUserService>();
        services.AddScoped<INotifyNetInAppService,        EFInAppService>();

        // Internal senders
        services.AddScoped<IInAppSender, EFInAppSender>();

        // Execution engine
        services.AddScoped<INotificationExecutor, NotificationExecutor>();

        // Startup validation — warns if IReceiverResolver is not registered
        services.AddHostedService<NotifyNetStartupValidator>();

        return services;
    }

    /// <summary>
    /// Applies any pending NotifyNet EF Core migrations and creates the 5 NotifyNet_ tables.
    /// Call this once in Program.cs after builder.Build():
    /// <code>
    ///     var app = builder.Build();
    ///     app.ApplyNotifyNetMigrations();
    /// </code>
    /// Safe to call on every startup — skips if tables are already up to date.
    /// </summary>
    public static IApplicationBuilder ApplyNotifyNetMigrations(this IApplicationBuilder app)
    {
        using var scope  = app.ApplicationServices.CreateScope();
        var db     = scope.ServiceProvider.GetRequiredService<NotifyNetDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<NotifyNetDbContext>>();

        try
        {
            var pending = db.Database.GetPendingMigrations().ToList();

            if (pending.Count == 0)
            {
                logger.LogInformation("NotifyNet: All tables are up to date — no migrations needed.");
                return app;
            }

            logger.LogInformation("NotifyNet: Applying {Count} migration(s): {Migrations}",
                pending.Count, string.Join(", ", pending));

            db.Database.Migrate();

            logger.LogInformation("NotifyNet: NotifyNet_ tables created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "NotifyNet: Migration failed. Check your connection string and DB permissions.");
            throw;
        }

        return app;
    }
}
