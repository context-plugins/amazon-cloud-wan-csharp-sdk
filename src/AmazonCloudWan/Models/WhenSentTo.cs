using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record WhenSentTo
{
    /// <summary>
    /// The list of destination segments when the service insertion action is send-to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WhenSentToSegmentsList")]
    public IReadOnlyList<string>? WhenSentToSegmentsList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WhenSentTo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WhenSentToSegmentsList.ValueEquals(other.WhenSentToSegmentsList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WhenSentToSegmentsList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
