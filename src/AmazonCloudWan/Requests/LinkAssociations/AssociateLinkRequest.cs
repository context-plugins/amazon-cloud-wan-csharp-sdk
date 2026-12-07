using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.LinkAssociations;

/// <summary>
/// The inputs of the AssociateLink operation.
/// </summary>
public sealed record AssociateLinkRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    public GlobalNetworksLinkAssociationsRequest? Body { get; init; }
}
