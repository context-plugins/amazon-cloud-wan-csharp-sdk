using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Sites;

/// <summary>
/// The inputs of the UpdateSite operation.
/// </summary>
public sealed record UpdateSiteRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// The ID of your site.
    /// </summary>
    public required string SiteId { get; init; }

    public GlobalNetworksSitesRequestUpdateSite? Body { get; init; }
}
