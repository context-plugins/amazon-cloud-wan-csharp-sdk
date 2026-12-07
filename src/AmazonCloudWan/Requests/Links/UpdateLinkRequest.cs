using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Links;

/// <summary>
/// The inputs of the UpdateLink operation.
/// </summary>
public sealed record UpdateLinkRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// The ID of the link.
    /// </summary>
    public required string LinkId { get; init; }

    public GlobalNetworksLinksRequestUpdateLink? Body { get; init; }
}
