namespace AmazonCloudWan.Requests.ConnectPeerAssociations;

/// <summary>
/// The inputs of the DisassociateConnectPeer operation.
/// </summary>
public sealed record DisassociateConnectPeerRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// The ID of the Connect peer to disassociate from a device.
    /// </summary>
    public required string ConnectPeerId { get; init; }
}
