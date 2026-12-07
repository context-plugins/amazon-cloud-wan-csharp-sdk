using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the ListCoreNetworkRoutingInformation operation.
/// </summary>
public sealed record ListCoreNetworkRoutingInformationRequest
{
    /// <summary>
    /// The ID of the core network to retrieve routing information for.
    /// </summary>
    public required string CoreNetworkId { get; init; }

    /// <summary>
    /// The maximum number of routing information entries to return in a single page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    public CoreNetworksCoreNetworkRoutingInformationRequest? Body { get; init; }
}
