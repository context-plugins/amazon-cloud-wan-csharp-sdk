using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the UpdateAttachmentNatConfiguration operation.
/// </summary>
public sealed record UpdateAttachmentNatConfigurationRequest
{
    /// <summary>
    /// The ID of the attachment to update the NAT configuration for.
    /// </summary>
    public required string AttachmentId { get; init; }

    public AttachmentsNatConfigurationRequest? Body { get; init; }
}
