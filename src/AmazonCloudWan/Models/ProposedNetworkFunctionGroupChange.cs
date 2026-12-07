using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record ProposedNetworkFunctionGroupChange
{
    /// <summary>
    /// The list of proposed changes to the key-value tags associated with the network function group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The proposed new attachment policy rule number for the network function group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentPolicyRuleNumber")]
    public int? AttachmentPolicyRuleNumber { get; init; }

    /// <summary>
    /// The proposed name change for the network function group name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkFunctionGroupName")]
    public string? NetworkFunctionGroupName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProposedNetworkFunctionGroupChange? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Tags.ValueEquals(other.Tags)
            && AttachmentPolicyRuleNumber.ValueEquals(other.AttachmentPolicyRuleNumber)
            && NetworkFunctionGroupName.ValueEquals(other.NetworkFunctionGroupName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Tags);
        hash.AddValue(AttachmentPolicyRuleNumber);
        hash.AddValue(NetworkFunctionGroupName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
