using System.Collections.Generic;

namespace AmazonCloudWan.Requests.Links;

/// <summary>
/// The inputs of the GetLinks operation.
/// </summary>
public sealed record GetLinksRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// One or more link IDs. The maximum is 10.
    /// </summary>
    public IReadOnlyList<string>? LinkIds { get; init; }

    /// <summary>
    /// The ID of the site.
    /// </summary>
    public string? SiteId { get; init; }

    /// <summary>
    /// The link type.
    /// </summary>
    public string? Type { get; init; }

    /// <summary>
    /// The link provider.
    /// </summary>
    public string? Provider { get; init; }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
