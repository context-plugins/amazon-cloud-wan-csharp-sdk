using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record ConnectPeerError
{
    /// <summary>
    /// The error code for the Connect peer request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Code")]
    public Code? Code { get; init; }

    /// <summary>
    /// The message associated with the error code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    /// <summary>
    /// The ARN of the requested Connect peer resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceArn")]
    public string? ResourceArn { get; init; }

    /// <summary>
    /// The ID of the Connect peer request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestId")]
    public string? RequestId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
