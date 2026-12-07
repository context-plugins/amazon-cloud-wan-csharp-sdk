using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record ProposedSegmentChange
{
    /// <summary>
    /// The list of key-value tags that changed for the segment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The rule number in the policy document that applies to this change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentPolicyRuleNumber")]
    public int? AttachmentPolicyRuleNumber { get; init; }

    /// <summary>
    /// The name of the segment to change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentName")]
    public string? SegmentName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProposedSegmentChange? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Tags.ValueEquals(other.Tags)
            && AttachmentPolicyRuleNumber.ValueEquals(other.AttachmentPolicyRuleNumber)
            && SegmentName.ValueEquals(other.SegmentName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Tags);
        hash.AddValue(AttachmentPolicyRuleNumber);
        hash.AddValue(SegmentName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
