using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.ConnectPeerAssociations;

/// <summary>
/// The inputs of the AssociateConnectPeer operation.
/// </summary>
public sealed record AssociateConnectPeerRequest
{
    /// <summary>
    /// The ID of your global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    public GlobalNetworksConnectPeerAssociationsRequest? Body { get; init; }
}
