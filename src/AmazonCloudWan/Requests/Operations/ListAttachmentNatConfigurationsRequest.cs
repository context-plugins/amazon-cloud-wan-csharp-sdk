using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the ListAttachmentNatConfigurations operation.
/// </summary>
public sealed record ListAttachmentNatConfigurationsRequest
{
    public NatConfigurationsRequest? Body { get; init; }
}
