namespace AmazonCloudWan.Requests.LinkAssociations;

/// <summary>
/// The inputs of the DisassociateLink operation.
/// </summary>
public sealed record DisassociateLinkRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// The ID of the device.
    /// </summary>
    public required string DeviceId { get; init; }

    /// <summary>
    /// The ID of the link.
    /// </summary>
    public required string LinkId { get; init; }
}
