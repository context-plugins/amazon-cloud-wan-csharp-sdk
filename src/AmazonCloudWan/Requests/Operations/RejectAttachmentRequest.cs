namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the RejectAttachment operation.
/// </summary>
public sealed record RejectAttachmentRequest
{
    /// <summary>
    /// The ID of the attachment.
    /// </summary>
    public required string AttachmentId { get; init; }
}
