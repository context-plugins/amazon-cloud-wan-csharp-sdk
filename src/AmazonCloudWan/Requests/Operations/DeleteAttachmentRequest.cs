namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the DeleteAttachment operation.
/// </summary>
public sealed record DeleteAttachmentRequest
{
    /// <summary>
    /// The ID of the attachment to delete.
    /// </summary>
    public required string AttachmentId { get; init; }
}
