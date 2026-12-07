using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the ListAttachments operation.
/// </summary>
public sealed record ListAttachmentsRequest
{
    /// <summary>
    /// The ID of a core network.
    /// </summary>
    public string? CoreNetworkId { get; init; }

    /// <summary>
    /// The type of attachment.
    /// </summary>
    public AttachmentTypeListAttachments? AttachmentType { get; init; }

    /// <summary>
    /// The Region where the edge is located.
    /// </summary>
    public string? EdgeLocation { get; init; }

    /// <summary>
    /// The state of the attachment.
    /// </summary>
    public StateListAttachments? State { get; init; }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
