using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the PutAttachmentRoutingPolicyLabel operation.
/// </summary>
public sealed record PutAttachmentRoutingPolicyLabelRequest
{
    public RoutingPolicyLabelRequest? Body { get; init; }
}
