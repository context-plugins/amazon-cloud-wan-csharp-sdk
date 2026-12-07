using System.Collections.Generic;

namespace AmazonCloudWan.Requests.CustomerGatewayAssociations;

/// <summary>
/// The inputs of the GetCustomerGatewayAssociations operation.
/// </summary>
public sealed record GetCustomerGatewayAssociationsRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// One or more customer gateway Amazon Resource Names (ARNs). The maximum is 10.
    /// </summary>
    public IReadOnlyList<string>? CustomerGatewayArns { get; init; }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
