using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record CoreNetworksCoreNetworkPolicyRequest
{
    /// <summary>
    /// The policy document.
    /// </summary>
    [JsonPropertyName("PolicyDocument")]
    public required string PolicyDocument
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// a core network policy description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ID of a core network policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestVersionId")]
    public int? LatestVersionId { get; init; }

    /// <summary>
    /// The client token associated with the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
