using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record GlobalNetworksRouteAnalysesRequest
{
    [JsonPropertyName("Source")]
    public required RouteAnalysisEndpointOptionsSpecification Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Destination")]
    public required RouteAnalysisEndpointOptionsSpecification Destination
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether to analyze the return path. The default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeReturnPath")]
    public bool? IncludeReturnPath { get; init; }

    /// <summary>
    /// Indicates whether to include the location of middlebox appliances in the route analysis. The default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseMiddleboxes")]
    public bool? UseMiddleboxes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
