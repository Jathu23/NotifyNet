namespace NotifyNet.Models;

public class EmailMessage
{
    /// <summary>Primary recipients.</summary>
    public required List<string> To { get; set; }

    /// <summary>Carbon copy recipients.</summary>
    public List<string> Cc { get; set; } = [];

    /// <summary>Blind carbon copy recipients.</summary>
    public List<string> Bcc { get; set; } = [];

    /// <summary>
    /// Reply-To address. When the recipient hits "Reply", this address is used.
    /// Defaults to From address if null.
    /// </summary>
    public string? ReplyTo { get; set; }

    /// <summary>Overrides provider default from-address.</summary>
    public string? From { get; set; }

    /// <summary>Overrides provider default sender display name.</summary>
    public string? FromName { get; set; }

    public required string Subject { get; set; }
    public required string Body    { get; set; }
    public bool IsHtml { get; set; } = true;

    /// <summary>
    /// File attachments to include in the email.
    /// Each attachment carries its content as a byte array.
    /// </summary>
    public List<EmailAttachment> Attachments { get; set; } = [];
}

public class EmailAttachment
{
    /// <summary>File name shown to the recipient. e.g. "invoice.pdf"</summary>
    public required string FileName    { get; set; }

    /// <summary>Raw file bytes.</summary>
    public required byte[] Content     { get; set; }

    /// <summary>MIME content type. e.g. "application/pdf", "image/png"</summary>
    public string ContentType { get; set; } = "application/octet-stream";
}
