using Microsoft.Extensions.DependencyInjection;
using NotifyNet.Abstractions;

namespace NotifyNet.SendGrid;

public static class DependencyInjection
{
    /// <summary>
    /// Registers SendGrid as the IEmailSender implementation.
    /// Call after AddNotifyNet().
    /// </summary>
    /// <example>
    /// services.AddNotifyNet(o => { ... })
    ///         .UseSendGrid(cfg =>
    ///         {
    ///             cfg.ApiKey    = "SG.xxxx";
    ///             cfg.FromEmail = "noreply@example.com";
    ///             cfg.FromName  = "My App";
    ///         });
    /// </example>
    public static IServiceCollection UseSendGrid(
        this IServiceCollection services,
        Action<SendGridConfig> configure)
    {
        services.Configure(configure);
        services.AddScoped<IEmailSender, SendGridEmailSender>();
        return services;
    }
}
