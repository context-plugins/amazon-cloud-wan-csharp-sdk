using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the UpdateNetworkResourceMetadata operation.
/// </summary>
public sealed record UpdateNetworkResourceMetadataRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// The ARN of the resource.
    /// </summary>
    public required string ResourceArn { get; init; }

    public GlobalNetworksNetworkResourcesMetadataRequest? Body { get; init; }
}
