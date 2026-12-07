namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the GetSiteToSiteVpnAttachment operation.
/// </summary>
public sealed record GetSiteToSiteVpnAttachmentRequest
{
    /// <summary>
    /// The ID of the attachment.
    /// </summary>
    public required string AttachmentId { get; init; }
}
