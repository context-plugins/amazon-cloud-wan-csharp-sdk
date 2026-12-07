using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.ResourcePolicy;

/// <summary>
/// The inputs of the PutResourcePolicy operation.
/// </summary>
public sealed record PutResourcePolicyRequest
{
    /// <summary>
    /// The ARN of the resource policy.
    /// </summary>
    public required string ResourceArn { get; init; }

    public ResourcePolicyRequest? Body { get; init; }
}
