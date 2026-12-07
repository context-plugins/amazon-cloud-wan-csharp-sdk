using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record RouteAnalysis
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalNetworkId")]
    public string? GlobalNetworkId { get; init; }

    /// <summary>
    /// The ID of the AWS account that created the route analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerAccountId")]
    public string? OwnerAccountId { get; init; }

    /// <summary>
    /// The ID of the route analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteAnalysisId")]
    public string? RouteAnalysisId { get; init; }

    /// <summary>
    /// The time that the analysis started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTimestamp")]
    public DateTimeOffset? StartTimestamp { get; init; }

    /// <summary>
    /// The status of the route analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusRouteAnalysis? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Source")]
    public RouteAnalysisEndpointOptions? Source { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Destination")]
    public RouteAnalysisEndpointOptions? Destination { get; init; }

    /// <summary>
    /// Indicates whether to analyze the return path. The return path is not analyzed if the forward path analysis does not succeed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeReturnPath")]
    public bool? IncludeReturnPath { get; init; }

    /// <summary>
    /// Indicates whether to include the location of middlebox appliances in the route analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseMiddleboxes")]
    public bool? UseMiddleboxes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ForwardPath")]
    public RouteAnalysisPath? ForwardPath { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnPath")]
    public RouteAnalysisPath? ReturnPath { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
