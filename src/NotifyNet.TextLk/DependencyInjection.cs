using Microsoft.Extensions.DependencyInjection;
using NotifyNet.Abstractions;

namespace NotifyNet.TextLk;

public static class DependencyInjection
{
    /// <summary>
    /// Registers TextLk as the SMS provider for NotifyNet.
    /// </summary>
    public static IServiceCollection UseTextLk(
        this IServiceCollection services,
        Action<TextLkConfig> configure)
    {
        var config = new TextLkConfig { ApiKey = string.Empty, SenderId = string.Empty };
        configure(config);

        services.AddOptions<TextLkConfig>()
                .Configure(opt =>
                {
                    opt.ApiKey   = config.ApiKey;
                    opt.SenderId = config.SenderId;
                });

        // Named client — no default headers; per-request headers set in TextLkSmsSender
        services.AddHttpClient("NotifyNet.TextLk");
        services.AddScoped<ISmsSender, TextLkSmsSender>();

        return services;
    }
}
