using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Sites;

/// <summary>
/// The inputs of the CreateSite operation.
/// </summary>
public sealed record CreateSiteRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    public GlobalNetworksSitesRequest? Body { get; init; }
}
