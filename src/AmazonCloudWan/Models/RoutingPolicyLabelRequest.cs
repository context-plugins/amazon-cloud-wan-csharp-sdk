using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record RoutingPolicyLabelRequest
{
    /// <summary>
    /// The ID of the core network containing the attachment.
    /// </summary>
    [JsonPropertyName("CoreNetworkId")]
    public required string CoreNetworkId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the attachment to apply the routing policy label to.
    /// </summary>
    [JsonPropertyName("AttachmentId")]
    public required string AttachmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The routing policy label to apply to the attachment.
    /// </summary>
    [JsonPropertyName("RoutingPolicyLabel")]
    public required string RoutingPolicyLabel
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
