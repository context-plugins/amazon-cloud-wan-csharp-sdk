using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the GetCoreNetworkPolicy operation.
/// </summary>
public sealed record GetCoreNetworkPolicyRequest
{
    /// <summary>
    /// The ID of a core network.
    /// </summary>
    public required string CoreNetworkId { get; init; }

    /// <summary>
    /// The ID of a core network policy version.
    /// </summary>
    public int? PolicyVersionId { get; init; }

    /// <summary>
    /// The alias of a core network policy
    /// </summary>
    public AliasGetCoreNetworkPolicy? Alias { get; init; }
}
