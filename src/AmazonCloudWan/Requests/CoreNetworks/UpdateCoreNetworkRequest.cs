using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.CoreNetworks;

/// <summary>
/// The inputs of the UpdateCoreNetwork operation.
/// </summary>
public sealed record UpdateCoreNetworkRequest
{
    /// <summary>
    /// The ID of a core network.
    /// </summary>
    public required string CoreNetworkId { get; init; }

    public CoreNetworksRequestUpdateCoreNetwork? Body { get; init; }
}
