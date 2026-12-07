using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.TransitGatewayConnectPeerAssociations;

/// <summary>
/// The inputs of the AssociateTransitGatewayConnectPeer operation.
/// </summary>
public sealed record AssociateTransitGatewayConnectPeerRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    public GlobalNetworksTransitGatewayConnectPeerAssociationsRequest? Body { get; init; }
}
