namespace AmazonCloudWan.Requests.VpcAttachments;

/// <summary>
/// The inputs of the GetVpcAttachment operation.
/// </summary>
public sealed record GetVpcAttachmentRequest
{
    /// <summary>
    /// The ID of the attachment.
    /// </summary>
    public required string AttachmentId { get; init; }
}
