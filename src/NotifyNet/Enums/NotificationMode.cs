namespace NotifyNet.Enums;

public enum NotificationMode
{
    /// <summary>Direct execution — no Hangfire, processed immediately.</summary>
    Immediate = 1,

    /// <summary>Hangfire scheduled — fires after the specified <c>Delay</c> duration.</summary>
    Delay = 2,

    /// <summary>Hangfire scheduled — fires at the exact <c>ScheduledAt</c> time.</summary>
    Scheduled = 3
}
