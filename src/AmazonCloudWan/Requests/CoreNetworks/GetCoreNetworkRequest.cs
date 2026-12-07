namespace AmazonCloudWan.Requests.CoreNetworks;

/// <summary>
/// The inputs of the GetCoreNetwork operation.
/// </summary>
public sealed record GetCoreNetworkRequest
{
    /// <summary>
    /// The ID of a core network.
    /// </summary>
    public required string CoreNetworkId { get; init; }
}
