namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the GetConnectAttachment operation.
/// </summary>
public sealed record GetConnectAttachmentRequest
{
    /// <summary>
    /// The ID of the attachment.
    /// </summary>
    public required string AttachmentId { get; init; }
}
