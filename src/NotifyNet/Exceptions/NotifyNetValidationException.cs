namespace NotifyNet.Exceptions;

/// <summary>
/// Thrown when a NotificationModel fails validation before entering the pipeline.
/// This is thrown synchronously from SendAsync() — caller must handle it.
/// </summary>
public class NotifyNetValidationException : Exception
{
    public IReadOnlyList<string> Errors { get; }

    public NotifyNetValidationException(string error)
        : base(error)
    {
        Errors = [error];
    }

    public NotifyNetValidationException(IReadOnlyList<string> errors)
        : base(string.Join("; ", errors))
    {
        Errors = errors;
    }
}
