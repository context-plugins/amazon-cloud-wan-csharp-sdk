using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record EdgeOverride
{
    /// <summary>
    /// The list of edge locations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EdgeSets")]
    public IReadOnlyList<IReadOnlyList<string>>? EdgeSets { get; init; }

    /// <summary>
    /// The edge that should be used when overriding the current edge order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseEdge")]
    public string? UseEdge { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EdgeOverride? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EdgeSets.ValueEquals(other.EdgeSets)
            && UseEdge.ValueEquals(other.UseEdge)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EdgeSets);
        hash.AddValue(UseEdge);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
