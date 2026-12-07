namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the GetTransitGatewayPeering operation.
/// </summary>
public sealed record GetTransitGatewayPeeringRequest
{
    /// <summary>
    /// The ID of the peering request.
    /// </summary>
    public required string PeeringId { get; init; }
}
