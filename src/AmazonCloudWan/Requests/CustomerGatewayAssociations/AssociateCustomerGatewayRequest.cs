using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.CustomerGatewayAssociations;

/// <summary>
/// The inputs of the AssociateCustomerGateway operation.
/// </summary>
public sealed record AssociateCustomerGatewayRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    public GlobalNetworksCustomerGatewayAssociationsRequest? Body { get; init; }
}
