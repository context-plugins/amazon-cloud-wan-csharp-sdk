namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the ListAttachmentRoutingPolicyAssociations operation.
/// </summary>
public sealed record ListAttachmentRoutingPolicyAssociationsRequest
{
    /// <summary>
    /// The ID of the core network to list attachment routing policy associations for.
    /// </summary>
    public required string CoreNetworkId { get; init; }

    /// <summary>
    /// The ID of a specific attachment to filter the routing policy associations.
    /// </summary>
    public string? AttachmentId { get; init; }

    /// <summary>
    /// The maximum number of results to return in a single page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
