using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record ListCoreNetworkRoutingInformationResponse
{
    /// <summary>
    /// The list of routing information for the core network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkRoutingInformation")]
    public IReadOnlyList<CoreNetworkRoutingInformation>? CoreNetworkRoutingInformation { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListCoreNetworkRoutingInformationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CoreNetworkRoutingInformation.ValueEquals(other.CoreNetworkRoutingInformation)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CoreNetworkRoutingInformation);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
