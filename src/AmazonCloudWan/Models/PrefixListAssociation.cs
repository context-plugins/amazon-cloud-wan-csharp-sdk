using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record PrefixListAssociation
{
    /// <summary>
    /// The ID of the core network in the association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkId")]
    public string? CoreNetworkId { get; init; }

    /// <summary>
    /// The ARN of the prefix list in the association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrefixListArn")]
    public string? PrefixListArn { get; init; }

    /// <summary>
    /// The alias of the prefix list in the association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrefixListAlias")]
    public string? PrefixListAlias { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
