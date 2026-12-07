namespace AmazonCloudWan.Requests.ConnectPeers;

/// <summary>
/// The inputs of the DeleteConnectPeer operation.
/// </summary>
public sealed record DeleteConnectPeerRequest
{
    /// <summary>
    /// The ID of the deleted Connect peer.
    /// </summary>
    public required string ConnectPeerId { get; init; }
}
