using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NotifyNet.Models.Internal;

namespace NotifyNet.Pipeline;

/// <summary>
/// Background service that reads from the in-memory channel
/// and routes each job to ModeRouter.
/// </summary>
internal sealed class ChannelWorker : BackgroundService
{
    private readonly Channel<NotificationJobContext> _channel;
    private readonly IServiceScopeFactory            _scopeFactory;
    private readonly ILogger<ChannelWorker>          _logger;

    public ChannelWorker(
        Channel<NotificationJobContext> channel,
        IServiceScopeFactory scopeFactory,
        ILogger<ChannelWorker> logger)
    {
        _channel      = channel;
        _scopeFactory = scopeFactory;
        _logger       = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var context in _channel.Reader.ReadAllAsync(stoppingToken))
        {
            // Each job gets its own scope — safe for scoped services (DbContext etc.)
            _ = Task.Run(async () =>
            {
                using var scope  = _scopeFactory.CreateScope();
                var       router = scope.ServiceProvider.GetRequiredService<ModeRouter>();

                try
                {
                    await router.RouteAsync(context, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "NotifyNet: Unhandled error routing notification Type={Type}, TenantId={Tenant}",
                        context.NotificationType, context.TenantId);
                }
            }, stoppingToken);
        }
    }
}
