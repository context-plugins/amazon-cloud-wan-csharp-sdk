namespace AmazonCloudWan.Requests.CustomerGatewayAssociations;

/// <summary>
/// The inputs of the DisassociateCustomerGateway operation.
/// </summary>
public sealed record DisassociateCustomerGatewayRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the customer gateway.
    /// </summary>
    public required string CustomerGatewayArn { get; init; }
}
