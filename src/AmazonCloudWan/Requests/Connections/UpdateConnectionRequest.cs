using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Connections;

/// <summary>
/// The inputs of the UpdateConnection operation.
/// </summary>
public sealed record UpdateConnectionRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// The ID of the connection.
    /// </summary>
    public required string ConnectionId { get; init; }

    public GlobalNetworksConnectionsRequestUpdateConnection? Body { get; init; }
}
