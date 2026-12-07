namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the ListCoreNetworkPolicyVersions operation.
/// </summary>
public sealed record ListCoreNetworkPolicyVersionsRequest
{
    /// <summary>
    /// The ID of a core network.
    /// </summary>
    public required string CoreNetworkId { get; init; }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
