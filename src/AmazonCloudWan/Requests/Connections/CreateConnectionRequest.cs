using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Connections;

/// <summary>
/// The inputs of the CreateConnection operation.
/// </summary>
public sealed record CreateConnectionRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    public GlobalNetworksConnectionsRequest? Body { get; init; }
}
