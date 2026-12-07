using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record ServiceInsertionSegments
{
    /// <summary>
    /// The list of segments associated with the send-via action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendVia")]
    public IReadOnlyList<string>? SendVia { get; init; }

    /// <summary>
    /// The list of segments associated with the send-to action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendTo")]
    public IReadOnlyList<string>? SendTo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceInsertionSegments? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SendVia.ValueEquals(other.SendVia)
            && SendTo.ValueEquals(other.SendTo)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SendVia);
        hash.AddValue(SendTo);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
