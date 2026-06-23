using NotifyNet.Models.Internal;

namespace NotifyNet.Abstractions;

/// <summary>
/// Schedules delayed or time-specific notifications via Hangfire.
/// Implemented in NotifyNet.Hangfire package.
/// </summary>
internal interface INotificationScheduler
{
    /// <summary>Schedule a notification to fire after a delay.</summary>
    Task ScheduleDelayAsync(NotificationJobContext context, TimeSpan delay);

    /// <summary>Schedule a notification to fire at a specific time.</summary>
    Task ScheduleAtAsync(NotificationJobContext context, DateTimeOffset scheduledAt);

    /// <summary>Cancel a scheduled job by Hangfire job ID. Returns true if deleted.</summary>
    Task<bool> CancelAsync(string hangfireJobId);
}
