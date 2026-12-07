namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the GetTransitGatewayRouteTableAttachment operation.
/// </summary>
public sealed record GetTransitGatewayRouteTableAttachmentRequest
{
    /// <summary>
    /// The ID of the transit gateway route table attachment.
    /// </summary>
    public required string AttachmentId { get; init; }
}
