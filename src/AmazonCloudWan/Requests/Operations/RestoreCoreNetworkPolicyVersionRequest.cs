namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the RestoreCoreNetworkPolicyVersion operation.
/// </summary>
public sealed record RestoreCoreNetworkPolicyVersionRequest
{
    /// <summary>
    /// The ID of a core network.
    /// </summary>
    public required string CoreNetworkId { get; init; }

    /// <summary>
    /// The ID of the policy version to restore.
    /// </summary>
    public required int PolicyVersionId { get; init; }
}
