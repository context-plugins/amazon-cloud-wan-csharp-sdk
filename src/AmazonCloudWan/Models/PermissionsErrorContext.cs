using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record PermissionsErrorContext
{
    /// <summary>
    /// The missing permissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MissingPermission")]
    public string? MissingPermission { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
