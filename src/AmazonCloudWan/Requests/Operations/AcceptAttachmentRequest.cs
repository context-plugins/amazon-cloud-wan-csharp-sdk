namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the AcceptAttachment operation.
/// </summary>
public sealed record AcceptAttachmentRequest
{
    /// <summary>
    /// The ID of the attachment.
    /// </summary>
    public required string AttachmentId { get; init; }
}
