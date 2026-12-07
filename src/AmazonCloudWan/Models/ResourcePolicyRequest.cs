using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record ResourcePolicyRequest
{
    /// <summary>
    /// The JSON resource policy document.
    /// </summary>
    [JsonPropertyName("PolicyDocument")]
    public required string PolicyDocument
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
