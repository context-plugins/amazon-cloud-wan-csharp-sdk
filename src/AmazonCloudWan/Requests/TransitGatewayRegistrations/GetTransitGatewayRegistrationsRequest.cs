using System.Collections.Generic;

namespace AmazonCloudWan.Requests.TransitGatewayRegistrations;

/// <summary>
/// The inputs of the GetTransitGatewayRegistrations operation.
/// </summary>
public sealed record GetTransitGatewayRegistrationsRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of one or more transit gateways. The maximum is 10.
    /// </summary>
    public IReadOnlyList<string>? TransitGatewayArns { get; init; }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
