using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.GlobalNetworks;

/// <summary>
/// The inputs of the CreateGlobalNetwork operation.
/// </summary>
public sealed record CreateGlobalNetworkRequest
{
    public GlobalNetworksRequest? Body { get; init; }
}
