using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.GlobalNetworks;

/// <summary>
/// The inputs of the UpdateGlobalNetwork operation.
/// </summary>
public sealed record UpdateGlobalNetworkRequest
{
    /// <summary>
    /// The ID of your global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    public GlobalNetworksRequestUpdateGlobalNetwork? Body { get; init; }
}
