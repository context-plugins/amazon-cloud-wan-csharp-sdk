namespace AmazonCloudWan.Requests.ConnectPeers;

/// <summary>
/// The inputs of the GetConnectPeer operation.
/// </summary>
public sealed record GetConnectPeerRequest
{
    /// <summary>
    /// The ID of the Connect peer.
    /// </summary>
    public required string ConnectPeerId { get; init; }
}
