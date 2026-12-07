using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record PutAttachmentRoutingPolicyLabelResponse
{
    /// <summary>
    /// The ID of the core network containing the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkId")]
    public string? CoreNetworkId { get; init; }

    /// <summary>
    /// The ID of the attachment that received the routing policy label.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentId")]
    public string? AttachmentId { get; init; }

    /// <summary>
    /// The routing policy label that was applied to the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingPolicyLabel")]
    public string? RoutingPolicyLabel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
