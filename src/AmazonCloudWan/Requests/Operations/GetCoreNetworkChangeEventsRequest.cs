namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the GetCoreNetworkChangeEvents operation.
/// </summary>
public sealed record GetCoreNetworkChangeEventsRequest
{
    /// <summary>
    /// The ID of a core network.
    /// </summary>
    public required string CoreNetworkId { get; init; }

    /// <summary>
    /// The ID of the policy version.
    /// </summary>
    public required int PolicyVersionId { get; init; }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
