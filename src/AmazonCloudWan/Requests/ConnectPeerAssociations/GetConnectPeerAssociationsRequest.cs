using System.Collections.Generic;

namespace AmazonCloudWan.Requests.ConnectPeerAssociations;

/// <summary>
/// The inputs of the GetConnectPeerAssociations operation.
/// </summary>
public sealed record GetConnectPeerAssociationsRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// The IDs of the Connect peers.
    /// </summary>
    public IReadOnlyList<string>? ConnectPeerIds { get; init; }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
