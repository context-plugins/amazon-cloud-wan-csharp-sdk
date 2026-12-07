using System.Collections.Generic;

namespace AmazonCloudWan.Requests.GlobalNetworks;

/// <summary>
/// The inputs of the DescribeGlobalNetworks operation.
/// </summary>
public sealed record DescribeGlobalNetworksRequest
{
    /// <summary>
    /// The IDs of one or more global networks. The maximum is 10.
    /// </summary>
    public IReadOnlyList<string>? GlobalNetworkIds { get; init; }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
