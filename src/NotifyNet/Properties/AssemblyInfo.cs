using System.Runtime.CompilerServices;

// Allow sibling packages to access internal types (IEmailSender, ISmsSender, INotificationExecutor, INotificationScheduler)
[assembly: InternalsVisibleTo("NotifyNet.EFCore")]
[assembly: InternalsVisibleTo("NotifyNet.Smtp")]
[assembly: InternalsVisibleTo("NotifyNet.SendGrid")]
[assembly: InternalsVisibleTo("NotifyNet.Hangfire")]
[assembly: InternalsVisibleTo("NotifyNet.TextLk")]
