using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record RoutingPolicyAssociationDetail
{
    /// <summary>
    /// The names of the routing policies in the association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingPolicyNames")]
    public IReadOnlyList<string>? RoutingPolicyNames { get; init; }

    /// <summary>
    /// The names of the segments that are shared with each other in the association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SharedSegments")]
    public IReadOnlyList<string>? SharedSegments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RoutingPolicyAssociationDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RoutingPolicyNames.ValueEquals(other.RoutingPolicyNames)
            && SharedSegments.ValueEquals(other.SharedSegments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RoutingPolicyNames);
        hash.AddValue(SharedSegments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
