using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Links;

/// <summary>
/// The inputs of the CreateLink operation.
/// </summary>
public sealed record CreateLinkRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    public GlobalNetworksLinksRequest? Body { get; init; }
}
