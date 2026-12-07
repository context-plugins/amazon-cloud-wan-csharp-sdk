using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record Via
{
    /// <summary>
    /// The list of network function groups associated with the service insertion action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkFunctionGroups")]
    public IReadOnlyList<NetworkFunctionGroup>? NetworkFunctionGroups { get; init; }

    /// <summary>
    /// Describes any edge overrides. An edge override is a specific edge to be used for traffic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WithEdgeOverrides")]
    public IReadOnlyList<EdgeOverride>? WithEdgeOverrides { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Via? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkFunctionGroups.ValueEquals(other.NetworkFunctionGroups)
            && WithEdgeOverrides.ValueEquals(other.WithEdgeOverrides)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkFunctionGroups);
        hash.AddValue(WithEdgeOverrides);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
