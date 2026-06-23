using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NotifyNet.Abstractions;

namespace NotifyNet.EFCore.Services;

/// <summary>
/// Runs once at startup and logs the active receiver resolution strategy.
///
/// Resolution order (NotificationExecutor):
///   1. DirectContact     — explicit emails/phones in NotificationModel
///   2. NotifyNet_Users   — built-in user table (register users via INotifyNetUserService)
///   3. IReceiverResolver — optional custom implementation (advanced / existing user tables)
///
/// IReceiverResolver is NOT required — the built-in Users table covers most cases.
/// </summary>
internal sealed class NotifyNetStartupValidator : IHostedService
{
    private readonly IServiceProvider _sp;
    private readonly ILogger<NotifyNetStartupValidator> _logger;

    public NotifyNetStartupValidator(IServiceProvider sp, ILogger<NotifyNetStartupValidator> logger)
    {
        _sp     = sp;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken ct)
    {
        using var scope  = _sp.CreateScope();
        var resolver = scope.ServiceProvider.GetService<IReceiverResolver>();

        if (resolver is not null)
        {
            _logger.LogInformation(
                "NotifyNet: Custom IReceiverResolver registered ({Type}). " +
                "Will be used as fallback after DirectContact and NotifyNet_Users table lookup.",
                resolver.GetType().Name);
        }
        else
        {
            _logger.LogInformation(
                "NotifyNet: Initialized. Receiver resolution: DirectContact → NotifyNet_Users table. " +
                "Register users via INotifyNetUserService to send by ReceiverId.");
        }

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
}
