using NotifyNet.Abstractions;
using NotifyNet.Models.Internal;

namespace NotifyNet.Pipeline;

/// <summary>
/// Default no-op scheduler registered by AddNotifyNet().
/// Replaced by the real HangfireScheduler when UseHangfire() is called.
/// With this stub, Delay/Scheduled modes are silently ignored.
/// </summary>
internal sealed class NoOpNotificationScheduler : INotificationScheduler
{
    public Task ScheduleDelayAsync(NotificationJobContext context, TimeSpan delay)
        => Task.CompletedTask;

    public Task ScheduleAtAsync(NotificationJobContext context, DateTimeOffset scheduledAt)
        => Task.CompletedTask;

    public Task<bool> CancelAsync(string hangfireJobId)
        => Task.FromResult(false);
}
