using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record CoreNetworkRoutingInformation
{
    /// <summary>
    /// The IP prefix for the route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Prefix")]
    public string? Prefix { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextHop")]
    public RoutingInformationNextHop? NextHop { get; init; }

    /// <summary>
    /// The BGP local preference value for the route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalPreference")]
    public string? LocalPreference { get; init; }

    /// <summary>
    /// The BGP Multi-Exit Discriminator (MED) value for the route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Med")]
    public string? Med { get; init; }

    /// <summary>
    /// The BGP AS path for the route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AsPath")]
    public IReadOnlyList<string>? AsPath { get; init; }

    /// <summary>
    /// The BGP community values for the route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Communities")]
    public IReadOnlyList<string>? Communities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CoreNetworkRoutingInformation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Prefix.ValueEquals(other.Prefix)
            && NextHop.ValueEquals(other.NextHop)
            && LocalPreference.ValueEquals(other.LocalPreference)
            && Med.ValueEquals(other.Med)
            && AsPath.ValueEquals(other.AsPath)
            && Communities.ValueEquals(other.Communities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Prefix);
        hash.AddValue(NextHop);
        hash.AddValue(LocalPreference);
        hash.AddValue(Med);
        hash.AddValue(AsPath);
        hash.AddValue(Communities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
