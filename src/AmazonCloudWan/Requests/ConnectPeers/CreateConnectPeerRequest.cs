using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.ConnectPeers;

/// <summary>
/// The inputs of the CreateConnectPeer operation.
/// </summary>
public sealed record CreateConnectPeerRequest
{
    public ConnectPeersRequest? Body { get; init; }
}
