namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the DeleteCoreNetworkPolicyVersion operation.
/// </summary>
public sealed record DeleteCoreNetworkPolicyVersionRequest
{
    /// <summary>
    /// The ID of a core network for the deleted policy.
    /// </summary>
    public required string CoreNetworkId { get; init; }

    /// <summary>
    /// The version ID of the deleted policy.
    /// </summary>
    public required int PolicyVersionId { get; init; }
}
