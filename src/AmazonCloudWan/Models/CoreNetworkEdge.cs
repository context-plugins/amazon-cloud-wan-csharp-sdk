using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record CoreNetworkEdge
{
    /// <summary>
    /// The Region where a core network edge is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EdgeLocation")]
    public string? EdgeLocation { get; init; }

    /// <summary>
    /// The ASN of a core network edge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Asn")]
    public int? Asn { get; init; }

    /// <summary>
    /// The inside IP addresses used for core network edges.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InsideCidrBlocks")]
    public IReadOnlyList<string>? InsideCidrBlocks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CoreNetworkEdge? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EdgeLocation.ValueEquals(other.EdgeLocation)
            && Asn.ValueEquals(other.Asn)
            && InsideCidrBlocks.ValueEquals(other.InsideCidrBlocks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EdgeLocation);
        hash.AddValue(Asn);
        hash.AddValue(InsideCidrBlocks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
