using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NotifyNet.Abstractions;
using NotifyNet.Models.Internal;
using NotifyNet.Options;
using NotifyNet.Pipeline;
using NotifyNet.Services;

namespace NotifyNet;

public static class DependencyInjection
{
    /// <summary>
    /// Registers NotifyNet core services.
    /// Call .UseEFCore() and .UseHangfire() and a provider (.UseSmtp() / .UseSendGrid()) after this.
    /// </summary>
    public static IServiceCollection AddNotifyNet(
        this IServiceCollection services,
        Action<NotifyNetOptions> configure)
    {
        var options = new NotifyNetOptions();
        configure(options);

        // Register options as singleton + IOptions<NotifyNetOptions> for DI consumers
        services.AddSingleton(options);
        services.AddSingleton<IOptions<NotifyNetOptions>>(
            new OptionsWrapper<NotifyNetOptions>(options));

        // Unsubscribe token service — only registered when configured
        if (options.IsUnsubscribeConfigured)
            services.AddSingleton<IUnsubscribeTokenService, UnsubscribeTokenService>();

        // In-memory channel — singleton, shared across the app
        services.AddSingleton(_ =>
            Channel.CreateBounded<NotificationJobContext>(
                new BoundedChannelOptions(options.ChannelCapacity)
                {
                    FullMode    = BoundedChannelFullMode.Wait,
                    SingleWriter = false,
                    SingleReader = false
                }));

        // Core pipeline — no-ops replaced by UseEFCore() / UseHangfire()
        services.AddScoped<INotificationExecutor,  NoOpNotificationExecutor>();
        services.AddScoped<INotificationScheduler, NoOpNotificationScheduler>();
        services.AddScoped<ModeRouter>();
        services.AddSingleton<INotificationService, NotificationService>();
        services.AddHostedService<ChannelWorker>();

        return services;
    }
}
