using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record CoreNetworksCoreNetworkRoutingInformationRequest
{
    /// <summary>
    /// The name of the segment to filter routing information by.
    /// </summary>
    [JsonPropertyName("SegmentName")]
    public required string SegmentName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The edge location to filter routing information by.
    /// </summary>
    [JsonPropertyName("EdgeLocation")]
    public required string EdgeLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Filters to apply based on next hop information. Each filter value must exactly match the corresponding next hop value. Values for the same filter are joined with OR, and different filters are joined with AND. The following filters are supported: core-network-attachment-id: The ID of the core network attachment for the next hop, for example attachment-0123456789abcdef0. segment-name: The name of the segment for the next hop. edge-location: The edge location for the next hop, for example us-east-1. resource-id: The ID of the resource for the next hop. resource-type: The type of resource for the
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextHopFilters")]
    public IReadOnlyDictionary<string, JsonElement>? NextHopFilters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Exact prefix values to match when filtering routing information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExactPrefixMatches")]
    public IReadOnlyList<string>? ExactPrefixMatches { get; init; }

    /// <summary>
    /// Filters routing information based on the longest prefix that matches each provided IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LongestPrefixMatches")]
    public IReadOnlyList<string>? LongestPrefixMatches { get; init; }

    /// <summary>
    /// Prefix values to filter routing information whose prefix is a subnet of the prefixes provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetOfMatches")]
    public IReadOnlyList<string>? SubnetOfMatches { get; init; }

    /// <summary>
    /// Prefix values to filter routing information whose prefix is a supernet of the prefixes provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupernetOfMatches")]
    public IReadOnlyList<string>? SupernetOfMatches { get; init; }

    /// <summary>
    /// Local preference values to match when filtering routing information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalPreferenceMatches")]
    public IReadOnlyList<string>? LocalPreferenceMatches { get; init; }

    /// <summary>
    /// Exact AS path values to match when filtering routing information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExactAsPathMatches")]
    public IReadOnlyList<string>? ExactAsPathMatches { get; init; }

    /// <summary>
    /// Multi-Exit Discriminator (MED) values to match when filtering routing information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MedMatches")]
    public IReadOnlyList<string>? MedMatches { get; init; }

    /// <summary>
    /// BGP community values to match when filtering routing information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CommunityMatches")]
    public IReadOnlyList<string>? CommunityMatches { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CoreNetworksCoreNetworkRoutingInformationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SegmentName.ValueEquals(other.SegmentName)
            && EdgeLocation.ValueEquals(other.EdgeLocation)
            && NextHopFilters.ValueEquals(other.NextHopFilters)
            && ExactPrefixMatches.ValueEquals(other.ExactPrefixMatches)
            && LongestPrefixMatches.ValueEquals(other.LongestPrefixMatches)
            && SubnetOfMatches.ValueEquals(other.SubnetOfMatches)
            && SupernetOfMatches.ValueEquals(other.SupernetOfMatches)
            && LocalPreferenceMatches.ValueEquals(other.LocalPreferenceMatches)
            && ExactAsPathMatches.ValueEquals(other.ExactAsPathMatches)
            && MedMatches.ValueEquals(other.MedMatches)
            && CommunityMatches.ValueEquals(other.CommunityMatches)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SegmentName);
        hash.AddValue(EdgeLocation);
        hash.AddValue(NextHopFilters);
        hash.AddValue(ExactPrefixMatches);
        hash.AddValue(LongestPrefixMatches);
        hash.AddValue(SubnetOfMatches);
        hash.AddValue(SupernetOfMatches);
        hash.AddValue(LocalPreferenceMatches);
        hash.AddValue(ExactAsPathMatches);
        hash.AddValue(MedMatches);
        hash.AddValue(CommunityMatches);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
