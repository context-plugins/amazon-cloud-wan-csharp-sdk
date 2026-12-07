namespace AmazonCloudWan.Requests.TransitGatewayRegistrations;

/// <summary>
/// The inputs of the DeregisterTransitGateway operation.
/// </summary>
public sealed record DeregisterTransitGatewayRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the transit gateway.
    /// </summary>
    public required string TransitGatewayArn { get; init; }
}
