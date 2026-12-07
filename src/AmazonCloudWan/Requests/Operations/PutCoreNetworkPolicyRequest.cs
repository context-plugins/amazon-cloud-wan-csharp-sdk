using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the PutCoreNetworkPolicy operation.
/// </summary>
public sealed record PutCoreNetworkPolicyRequest
{
    /// <summary>
    /// The ID of a core network.
    /// </summary>
    public required string CoreNetworkId { get; init; }

    public CoreNetworksCoreNetworkPolicyRequest? Body { get; init; }
}
