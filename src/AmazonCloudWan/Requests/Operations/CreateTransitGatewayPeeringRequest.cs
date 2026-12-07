using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the CreateTransitGatewayPeering operation.
/// </summary>
public sealed record CreateTransitGatewayPeeringRequest
{
    public TransitGatewayPeeringsRequest? Body { get; init; }
}
