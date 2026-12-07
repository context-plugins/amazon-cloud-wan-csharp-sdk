namespace AmazonCloudWan.Requests.CoreNetworks;

/// <summary>
/// The inputs of the DeleteCoreNetwork operation.
/// </summary>
public sealed record DeleteCoreNetworkRequest
{
    /// <summary>
    /// The network ID of the deleted core network.
    /// </summary>
    public required string CoreNetworkId { get; init; }
}
