namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the ExecuteCoreNetworkChangeSet operation.
/// </summary>
public sealed record ExecuteCoreNetworkChangeSetRequest
{
    /// <summary>
    /// The ID of a core network.
    /// </summary>
    public required string CoreNetworkId { get; init; }

    /// <summary>
    /// The ID of the policy version.
    /// </summary>
    public required int PolicyVersionId { get; init; }
}
