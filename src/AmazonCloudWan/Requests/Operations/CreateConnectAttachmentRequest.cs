using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the CreateConnectAttachment operation.
/// </summary>
public sealed record CreateConnectAttachmentRequest
{
    public ConnectAttachmentsRequest? Body { get; init; }
}
