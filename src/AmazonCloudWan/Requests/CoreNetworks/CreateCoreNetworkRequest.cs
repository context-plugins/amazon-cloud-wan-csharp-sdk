using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.CoreNetworks;

/// <summary>
/// The inputs of the CreateCoreNetwork operation.
/// </summary>
public sealed record CreateCoreNetworkRequest
{
    public CoreNetworksRequest? Body { get; init; }
}
