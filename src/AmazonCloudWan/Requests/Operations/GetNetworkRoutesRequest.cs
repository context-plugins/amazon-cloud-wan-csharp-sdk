using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the GetNetworkRoutes operation.
/// </summary>
public sealed record GetNetworkRoutesRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    public GlobalNetworksNetworkRoutesRequest? Body { get; init; }
}
