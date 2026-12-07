namespace AmazonCloudWan.Requests.Links;

/// <summary>
/// The inputs of the DeleteLink operation.
/// </summary>
public sealed record DeleteLinkRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// The ID of the link.
    /// </summary>
    public required string LinkId { get; init; }
}
