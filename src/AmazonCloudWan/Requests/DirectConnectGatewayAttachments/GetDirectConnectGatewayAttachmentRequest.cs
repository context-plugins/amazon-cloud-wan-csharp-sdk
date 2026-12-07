namespace AmazonCloudWan.Requests.DirectConnectGatewayAttachments;

/// <summary>
/// The inputs of the GetDirectConnectGatewayAttachment operation.
/// </summary>
public sealed record GetDirectConnectGatewayAttachmentRequest
{
    /// <summary>
    /// The ID of the Direct Connect gateway attachment that you want to see details about.
    /// </summary>
    public required string AttachmentId { get; init; }
}
