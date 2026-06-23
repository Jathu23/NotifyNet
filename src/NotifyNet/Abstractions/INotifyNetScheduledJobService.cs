using NotifyNet.Models.Responses;

namespace NotifyNet.Abstractions;

/// <summary>
/// Manage scheduled (one-time, future) notifications queued via Hangfire.
/// Use INotificationService.SendAsync() with Mode=Scheduled to create them.
/// Use this service to list pending jobs and cancel before they fire.
/// </summary>
public interface INotifyNetScheduledJobService
{
    /// <summary>List all pending scheduled notification jobs.</summary>
    Task<IReadOnlyList<ScheduledJobDto>> GetPendingAsync(CancellationToken ct = default);

    /// <summary>
    /// Cancel a scheduled job before it fires.
    /// jobId comes from GetPendingAsync().
    /// Returns true if the job was found and deleted.
    /// </summary>
    Task<bool> CancelAsync(string jobId, CancellationToken ct = default);
}
