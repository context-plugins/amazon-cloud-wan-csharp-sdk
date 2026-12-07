using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record PrefixListRequest
{
    /// <summary>
    /// The ID of the core network to associate with the prefix list.
    /// </summary>
    [JsonPropertyName("CoreNetworkId")]
    public required string CoreNetworkId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the prefix list to associate with the core network.
    /// </summary>
    [JsonPropertyName("PrefixListArn")]
    public required string PrefixListArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional alias for the prefix list association.
    /// </summary>
    [JsonPropertyName("PrefixListAlias")]
    public required string PrefixListAlias
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
