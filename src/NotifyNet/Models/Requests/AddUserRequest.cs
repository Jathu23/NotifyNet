namespace NotifyNet.Models.Requests;

public class AddUserRequest
{
    /// <summary>
    /// The host application's user ID — globally unique.
    /// Same value used as ReceiverId in NotificationModel.
    /// </summary>
    public required string UserId      { get; set; }

    public string?         DisplayName { get; set; }
}
