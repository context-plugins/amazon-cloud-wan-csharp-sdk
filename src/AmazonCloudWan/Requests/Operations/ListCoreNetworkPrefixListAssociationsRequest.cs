namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the ListCoreNetworkPrefixListAssociations operation.
/// </summary>
public sealed record ListCoreNetworkPrefixListAssociationsRequest
{
    /// <summary>
    /// The ID of the core network to list prefix list associations for.
    /// </summary>
    public required string CoreNetworkId { get; init; }

    /// <summary>
    /// The ARN of a specific prefix list to filter the associations.
    /// </summary>
    public string? PrefixListArn { get; init; }

    /// <summary>
    /// The maximum number of results to return in a single page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
