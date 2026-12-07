using System.Collections.Generic;

namespace AmazonCloudWan.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The tag keys to remove from the specified resource.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
