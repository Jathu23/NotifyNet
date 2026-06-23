namespace NotifyNet.Models;

public class SmsMessage
{
    /// <summary>Phone numbers in E.164 format (e.g. +94771234567).</summary>
    public List<string> To   { get; set; } = [];

    /// <summary>Plain text message body.</summary>
    public string       Body { get; set; } = string.Empty;
}
