namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the RemoveAttachmentRoutingPolicyLabel operation.
/// </summary>
public sealed record RemoveAttachmentRoutingPolicyLabelRequest
{
    /// <summary>
    /// The ID of the core network containing the attachment.
    /// </summary>
    public required string CoreNetworkId { get; init; }

    /// <summary>
    /// The ID of the attachment to remove the routing policy label from.
    /// </summary>
    public required string AttachmentId { get; init; }
}
