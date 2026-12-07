using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the CreateTransitGatewayRouteTableAttachment operation.
/// </summary>
public sealed record CreateTransitGatewayRouteTableAttachmentRequest
{
    public TransitGatewayRouteTableAttachmentsRequest? Body { get; init; }
}
