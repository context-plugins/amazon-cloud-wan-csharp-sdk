namespace AmazonCloudWan.Requests.ConnectPeers;

/// <summary>
/// The inputs of the ListConnectPeers operation.
/// </summary>
public sealed record ListConnectPeersRequest
{
    /// <summary>
    /// The ID of a core network.
    /// </summary>
    public string? CoreNetworkId { get; init; }

    /// <summary>
    /// The ID of the attachment.
    /// </summary>
    public string? ConnectAttachmentId { get; init; }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
