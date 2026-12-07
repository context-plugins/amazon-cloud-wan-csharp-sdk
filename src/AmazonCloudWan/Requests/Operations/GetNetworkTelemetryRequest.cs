namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the GetNetworkTelemetry operation.
/// </summary>
public sealed record GetNetworkTelemetryRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// The ID of a core network.
    /// </summary>
    public string? CoreNetworkId { get; init; }

    /// <summary>
    /// The ARN of the gateway.
    /// </summary>
    public string? RegisteredGatewayArn { get; init; }

    /// <summary>
    /// The Amazon Web Services Region.
    /// </summary>
    public string? AwsRegion { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID.
    /// </summary>
    public string? AccountId { get; init; }

    /// <summary>
    /// The resource type. The following are the supported resource types: connect-peer transit-gateway-connect-peer vpn-connection
    /// </summary>
    public string? ResourceType { get; init; }

    /// <summary>
    /// The ARN of the resource.
    /// </summary>
    public string? ResourceArn { get; init; }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
