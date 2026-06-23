using Microsoft.Extensions.DependencyInjection;
using NotifyNet.Abstractions;

namespace NotifyNet.Smtp;

public static class DependencyInjection
{
    /// <summary>
    /// Registers MailKit SMTP as the IEmailSender implementation.
    /// Call after AddNotifyNet().
    /// </summary>
    /// <example>
    /// services.AddNotifyNet(o => { ... })
    ///         .UseSmtp(cfg =>
    ///         {
    ///             cfg.Host      = "smtp.example.com";
    ///             cfg.Port      = 587;
    ///             cfg.Username  = "user@example.com";
    ///             cfg.Password  = "secret";
    ///             cfg.FromEmail = "noreply@example.com";
    ///             cfg.FromName  = "My App";
    ///         });
    /// </example>
    public static IServiceCollection UseSmtp(
        this IServiceCollection services,
        Action<SmtpConfig> configure)
    {
        services.Configure(configure);
        services.AddScoped<IEmailSender, SmtpEmailSender>();
        return services;
    }
}
