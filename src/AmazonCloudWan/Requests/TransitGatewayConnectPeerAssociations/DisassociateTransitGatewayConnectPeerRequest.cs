namespace AmazonCloudWan.Requests.TransitGatewayConnectPeerAssociations;

/// <summary>
/// The inputs of the DisassociateTransitGatewayConnectPeer operation.
/// </summary>
public sealed record DisassociateTransitGatewayConnectPeerRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the transit gateway Connect peer.
    /// </summary>
    public required string TransitGatewayConnectPeerArn { get; init; }
}
