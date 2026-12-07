namespace AmazonCloudWan.Requests.CoreNetworks;

/// <summary>
/// The inputs of the DeleteCoreNetworkPrefixListAssociation operation.
/// </summary>
public sealed record DeleteCoreNetworkPrefixListAssociationRequest
{
    /// <summary>
    /// The ID of the core network from which to delete the prefix list association.
    /// </summary>
    public required string CoreNetworkId { get; init; }

    /// <summary>
    /// The ARN of the prefix list to disassociate from the core network.
    /// </summary>
    public required string PrefixListArn { get; init; }
}
