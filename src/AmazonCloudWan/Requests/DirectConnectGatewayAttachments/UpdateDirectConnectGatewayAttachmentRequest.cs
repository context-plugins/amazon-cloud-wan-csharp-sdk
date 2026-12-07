using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.DirectConnectGatewayAttachments;

/// <summary>
/// The inputs of the UpdateDirectConnectGatewayAttachment operation.
/// </summary>
public sealed record UpdateDirectConnectGatewayAttachmentRequest
{
    /// <summary>
    /// The ID of the Direct Connect gateway attachment for the updated edge locations.
    /// </summary>
    public required string AttachmentId { get; init; }

    public DirectConnectGatewayAttachmentsRequestUpdateDirectConnectGatewayAttachment? Body { get; init; }
}
