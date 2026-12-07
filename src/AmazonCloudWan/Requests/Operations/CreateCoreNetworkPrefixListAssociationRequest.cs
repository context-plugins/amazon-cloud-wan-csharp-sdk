using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the CreateCoreNetworkPrefixListAssociation operation.
/// </summary>
public sealed record CreateCoreNetworkPrefixListAssociationRequest
{
    public PrefixListRequest? Body { get; init; }
}
