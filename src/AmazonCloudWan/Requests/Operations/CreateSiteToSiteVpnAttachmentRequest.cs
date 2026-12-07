using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the CreateSiteToSiteVpnAttachment operation.
/// </summary>
public sealed record CreateSiteToSiteVpnAttachmentRequest
{
    public SiteToSiteVpnAttachmentsRequest? Body { get; init; }
}
