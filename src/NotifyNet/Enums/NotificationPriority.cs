namespace NotifyNet.Enums;

public enum NotificationPriority
{
    /// <summary>Low priority — bulk/promo notifications. Maps to "low" Hangfire queue.</summary>
    Low = 1,

    /// <summary>Normal priority — standard notifications. Maps to "default" Hangfire queue.</summary>
    Normal = 2,

    /// <summary>High priority — OTP, urgent alerts. Maps to "critical" Hangfire queue.</summary>
    High = 3
}
