using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record GlobalNetworksNetworkRoutesRequest
{
    [JsonPropertyName("RouteTableIdentifier")]
    public required RouteTableIdentifier RouteTableIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An exact CIDR block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExactCidrMatches")]
    public IReadOnlyList<string>? ExactCidrMatches { get; init; }

    /// <summary>
    /// The most specific route that matches the traffic (longest prefix match).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LongestPrefixMatches")]
    public IReadOnlyList<string>? LongestPrefixMatches { get; init; }

    /// <summary>
    /// The routes with a subnet that match the specified CIDR filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetOfMatches")]
    public IReadOnlyList<string>? SubnetOfMatches { get; init; }

    /// <summary>
    /// The routes with a CIDR that encompasses the CIDR filter. Example: If you specify 10.0.1.0/30, then the result returns 10.0.1.0/29.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupernetOfMatches")]
    public IReadOnlyList<string>? SupernetOfMatches { get; init; }

    /// <summary>
    /// The IDs of the prefix lists.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrefixListIds")]
    public IReadOnlyList<string>? PrefixListIds { get; init; }

    /// <summary>
    /// The route states.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("States")]
    public IReadOnlyList<StateGlobalNetworksNetworkRoutesRequest>? States { get; init; }

    /// <summary>
    /// The route types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Types")]
    public IReadOnlyList<TypeGlobalNetworksNetworkRoutesRequest>? Types { get; init; }

    /// <summary>
    /// Filter by route table destination. Possible Values: TRANSIT_GATEWAY_ATTACHMENT_ID, RESOURCE_ID, or RESOURCE_TYPE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationFilters")]
    public IReadOnlyDictionary<string, JsonElement>? DestinationFilters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GlobalNetworksNetworkRoutesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RouteTableIdentifier.ValueEquals(other.RouteTableIdentifier)
            && ExactCidrMatches.ValueEquals(other.ExactCidrMatches)
            && LongestPrefixMatches.ValueEquals(other.LongestPrefixMatches)
            && SubnetOfMatches.ValueEquals(other.SubnetOfMatches)
            && SupernetOfMatches.ValueEquals(other.SupernetOfMatches)
            && PrefixListIds.ValueEquals(other.PrefixListIds)
            && States.ValueEquals(other.States)
            && Types.ValueEquals(other.Types)
            && DestinationFilters.ValueEquals(other.DestinationFilters)
            && MaxResults.ValueEquals(other.MaxResults)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RouteTableIdentifier);
        hash.AddValue(ExactCidrMatches);
        hash.AddValue(LongestPrefixMatches);
        hash.AddValue(SubnetOfMatches);
        hash.AddValue(SupernetOfMatches);
        hash.AddValue(PrefixListIds);
        hash.AddValue(States);
        hash.AddValue(Types);
        hash.AddValue(DestinationFilters);
        hash.AddValue(MaxResults);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
