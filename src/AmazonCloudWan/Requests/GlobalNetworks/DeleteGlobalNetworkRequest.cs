namespace AmazonCloudWan.Requests.GlobalNetworks;

/// <summary>
/// The inputs of the DeleteGlobalNetwork operation.
/// </summary>
public sealed record DeleteGlobalNetworkRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }
}
