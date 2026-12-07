using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record CreateCoreNetworkResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetwork")]
    public CoreNetwork? CoreNetwork { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
