using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record CoreNetworkSegmentEdgeIdentifier
{
    /// <summary>
    /// The ID of a core network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkId")]
    public string? CoreNetworkId { get; init; }

    /// <summary>
    /// The name of the segment edge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentName")]
    public string? SegmentName { get; init; }

    /// <summary>
    /// The Region where the segment edge is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EdgeLocation")]
    public string? EdgeLocation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
