using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.VpcAttachments;

/// <summary>
/// The inputs of the CreateVpcAttachment operation.
/// </summary>
public sealed record CreateVpcAttachmentRequest
{
    public VpcAttachmentsRequest? Body { get; init; }
}
