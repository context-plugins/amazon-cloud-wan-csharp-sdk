namespace AmazonCloudWan.Requests.CoreNetworks;

/// <summary>
/// The inputs of the ListCoreNetworks operation.
/// </summary>
public sealed record ListCoreNetworksRequest
{
    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
