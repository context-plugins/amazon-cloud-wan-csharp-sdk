using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.DirectConnectGatewayAttachments;

/// <summary>
/// The inputs of the CreateDirectConnectGatewayAttachment operation.
/// </summary>
public sealed record CreateDirectConnectGatewayAttachmentRequest
{
    public DirectConnectGatewayAttachmentsRequest? Body { get; init; }
}
