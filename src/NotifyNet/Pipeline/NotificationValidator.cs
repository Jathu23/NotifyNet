using NotifyNet.Enums;
using NotifyNet.Exceptions;
using NotifyNet.Models;

namespace NotifyNet.Pipeline;

internal static class NotificationValidator
{
    internal static void Validate(IReadOnlyList<NotificationModel> notifications)
    {
        var errors = new List<string>();

        for (int i = 0; i < notifications.Count; i++)
        {
            var n      = notifications[i];
            var prefix = notifications.Count > 1 ? $"[{i}] " : string.Empty;

            // WHO check
            bool hasReceiverId    = !string.IsNullOrWhiteSpace(n.ReceiverId);
            bool hasDirectContact = n.DirectContact is not null &&
                                    (n.DirectContact.Emails.Count > 0    ||
                                     n.DirectContact.Phones.Count > 0    ||
                                     n.DirectContact.FcmTokens.Count > 0);

            if (!hasReceiverId && !hasDirectContact)
                errors.Add($"{prefix}ReceiverId or DirectContact is required.");

            // WHAT check
            if (n.NotificationType == 0)
                errors.Add($"{prefix}NotificationType cannot be 0.");

            // WHEN check
            if (n.Mode == NotificationMode.Delay && n.Delay is null)
                errors.Add($"{prefix}Delay is required when Mode is Delay.");

            if (n.Mode == NotificationMode.Scheduled && n.ScheduledAt is null)
                errors.Add($"{prefix}ScheduledAt is required when Mode is Scheduled.");

            if (n.Mode == NotificationMode.Scheduled && n.ScheduledAt <= DateTimeOffset.UtcNow)
                errors.Add($"{prefix}ScheduledAt must be a future time.");
        }

        if (errors.Count > 0)
            throw new NotifyNetValidationException(errors);
    }
}
