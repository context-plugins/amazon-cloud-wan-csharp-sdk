namespace AmazonCloudWan.Requests.LinkAssociations;

/// <summary>
/// The inputs of the GetLinkAssociations operation.
/// </summary>
public sealed record GetLinkAssociationsRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// The ID of the device.
    /// </summary>
    public string? DeviceId { get; init; }

    /// <summary>
    /// The ID of the link.
    /// </summary>
    public string? LinkId { get; init; }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
