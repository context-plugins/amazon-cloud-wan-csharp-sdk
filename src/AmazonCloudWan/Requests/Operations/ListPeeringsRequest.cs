using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the ListPeerings operation.
/// </summary>
public sealed record ListPeeringsRequest
{
    /// <summary>
    /// The ID of a core network.
    /// </summary>
    public string? CoreNetworkId { get; init; }

    /// <summary>
    /// Returns a list of a peering requests.
    /// </summary>
    public PeeringTypeListPeerings? PeeringType { get; init; }

    /// <summary>
    /// Returns a list edge locations for the
    /// </summary>
    public string? EdgeLocation { get; init; }

    /// <summary>
    /// Returns a list of the peering request states.
    /// </summary>
    public StateListPeerings? State { get; init; }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
