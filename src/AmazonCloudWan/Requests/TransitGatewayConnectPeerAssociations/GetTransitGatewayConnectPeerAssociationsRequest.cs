using System.Collections.Generic;

namespace AmazonCloudWan.Requests.TransitGatewayConnectPeerAssociations;

/// <summary>
/// The inputs of the GetTransitGatewayConnectPeerAssociations operation.
/// </summary>
public sealed record GetTransitGatewayConnectPeerAssociationsRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// One or more transit gateway Connect peer Amazon Resource Names (ARNs).
    /// </summary>
    public IReadOnlyList<string>? TransitGatewayConnectPeerArns { get; init; }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
