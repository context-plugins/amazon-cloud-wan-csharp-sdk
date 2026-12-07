using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.TransitGatewayRegistrations;

/// <summary>
/// The inputs of the RegisterTransitGateway operation.
/// </summary>
public sealed record RegisterTransitGatewayRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    public GlobalNetworksTransitGatewayRegistrationsRequest? Body { get; init; }
}
