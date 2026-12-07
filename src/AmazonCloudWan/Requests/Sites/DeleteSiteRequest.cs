namespace AmazonCloudWan.Requests.Sites;

/// <summary>
/// The inputs of the DeleteSite operation.
/// </summary>
public sealed record DeleteSiteRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// The ID of the site.
    /// </summary>
    public required string SiteId { get; init; }
}
