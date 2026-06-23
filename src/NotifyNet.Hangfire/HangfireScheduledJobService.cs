using global::Hangfire;
using NotifyNet.Abstractions;
using NotifyNet.Models.Internal;
using NotifyNet.Models.Responses;
using System.Text.Json;
using HangfireMonitoring = global::Hangfire.Storage.Monitoring;

namespace NotifyNet.Hangfire;

internal sealed class HangfireScheduledJobService : INotifyNetScheduledJobService
{
    private readonly IBackgroundJobClient _client;

    public HangfireScheduledJobService(IBackgroundJobClient client)
    {
        _client = client;
    }

    public Task<IReadOnlyList<ScheduledJobDto>> GetPendingAsync(CancellationToken ct = default)
    {
        var monitor = JobStorage.Current.GetMonitoringApi();

        // Hangfire returns max 1000 at once — enough for most cases
        var scheduled = monitor.ScheduledJobs(0, 1000);

        var result = new List<ScheduledJobDto>();

        foreach (var (jobId, hangfireJob) in scheduled)
        {
            try
            {
                // Job args[0] is the serialized NotificationJobContext
                var args = hangfireJob.Job?.Args;
                if (args is not { Count: > 0 }) continue;

                var context = args[0] as NotificationJobContext
                    ?? DeserializeContext(args[0]);

                if (context is null) continue;

                result.Add(new ScheduledJobDto
                {
                    JobId            = jobId,
                    ReceiverId       = context.ReceiverId,
                    NotificationType = context.NotificationType,
                    TenantId         = context.TenantId,
                    ScheduledAt      = hangfireJob.ScheduledAt.HasValue
                                           ? new DateTimeOffset(hangfireJob.ScheduledAt.Value, TimeSpan.Zero)
                                           : DateTimeOffset.UtcNow,
                    Queue            = hangfireJob.Job?.Queue ?? "default"
                });
            }
            catch
            {
                // Skip unrecognised jobs (could be from other parts of the app)
            }
        }

        return Task.FromResult<IReadOnlyList<ScheduledJobDto>>(result);
    }

    public Task<bool> CancelAsync(string jobId, CancellationToken ct = default)
    {
        var deleted = _client.Delete(jobId);
        return Task.FromResult(deleted);
    }

    // Hangfire may deserialise args as JsonElement when types don't match exactly
    private static NotificationJobContext? DeserializeContext(object arg)
    {
        if (arg is JsonElement el)
            return JsonSerializer.Deserialize<NotificationJobContext>(el.GetRawText(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (arg is string json)
            return JsonSerializer.Deserialize<NotificationJobContext>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return null;
    }
}
