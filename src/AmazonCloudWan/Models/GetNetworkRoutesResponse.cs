using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record GetNetworkRoutesResponse
{
    /// <summary>
    /// The ARN of the route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteTableArn")]
    public string? RouteTableArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkSegmentEdge")]
    public CoreNetworkSegmentEdgeIdentifier? CoreNetworkSegmentEdge { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkNetworkFunctionGroup")]
    public CoreNetworkNetworkFunctionGroupIdentifier? CoreNetworkNetworkFunctionGroup { get; init; }

    /// <summary>
    /// The route table type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteTableType")]
    public RouteTableType? RouteTableType { get; init; }

    /// <summary>
    /// The route table creation time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteTableTimestamp")]
    public DateTimeOffset? RouteTableTimestamp { get; init; }

    /// <summary>
    /// The network routes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkRoutes")]
    public IReadOnlyList<NetworkRoute>? NetworkRoutes { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetNetworkRoutesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RouteTableArn.ValueEquals(other.RouteTableArn)
            && CoreNetworkSegmentEdge.ValueEquals(other.CoreNetworkSegmentEdge)
            && CoreNetworkNetworkFunctionGroup.ValueEquals(other.CoreNetworkNetworkFunctionGroup)
            && RouteTableType.ValueEquals(other.RouteTableType)
            && RouteTableTimestamp.ValueEquals(other.RouteTableTimestamp)
            && NetworkRoutes.ValueEquals(other.NetworkRoutes)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RouteTableArn);
        hash.AddValue(CoreNetworkSegmentEdge);
        hash.AddValue(CoreNetworkNetworkFunctionGroup);
        hash.AddValue(RouteTableType);
        hash.AddValue(RouteTableTimestamp);
        hash.AddValue(NetworkRoutes);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
