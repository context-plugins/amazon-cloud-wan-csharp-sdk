namespace AmazonCloudWan.Requests.ResourcePolicy;

/// <summary>
/// The inputs of the GetResourcePolicy operation.
/// </summary>
public sealed record GetResourcePolicyRequest
{
    /// <summary>
    /// The ARN of the resource.
    /// </summary>
    public required string ResourceArn { get; init; }
}
