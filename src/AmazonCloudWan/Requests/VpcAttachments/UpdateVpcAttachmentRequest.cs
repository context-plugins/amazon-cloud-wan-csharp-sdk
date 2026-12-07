using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.VpcAttachments;

/// <summary>
/// The inputs of the UpdateVpcAttachment operation.
/// </summary>
public sealed record UpdateVpcAttachmentRequest
{
    /// <summary>
    /// The ID of the attachment.
    /// </summary>
    public required string AttachmentId { get; init; }

    public VpcAttachmentsRequestUpdateVpcAttachment? Body { get; init; }
}
