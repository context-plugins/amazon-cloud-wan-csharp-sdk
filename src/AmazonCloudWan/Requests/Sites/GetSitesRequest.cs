using System.Collections.Generic;

namespace AmazonCloudWan.Requests.Sites;

/// <summary>
/// The inputs of the GetSites operation.
/// </summary>
public sealed record GetSitesRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// One or more site IDs. The maximum is 10.
    /// </summary>
    public IReadOnlyList<string>? SiteIds { get; init; }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
