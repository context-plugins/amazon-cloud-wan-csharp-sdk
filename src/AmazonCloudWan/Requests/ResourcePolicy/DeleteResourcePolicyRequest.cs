namespace AmazonCloudWan.Requests.ResourcePolicy;

/// <summary>
/// The inputs of the DeleteResourcePolicy operation.
/// </summary>
public sealed record DeleteResourcePolicyRequest
{
    /// <summary>
    /// The ARN of the policy to delete.
    /// </summary>
    public required string ResourceArn { get; init; }
}
