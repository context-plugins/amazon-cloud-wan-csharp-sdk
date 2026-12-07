using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record VpcAttachmentsRequestUpdateVpcAttachment
{
    /// <summary>
    /// Adds a subnet ARN to the VPC attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddSubnetArns")]
    public IReadOnlyList<string>? AddSubnetArns { get; init; }

    /// <summary>
    /// Removes a subnet ARN from the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveSubnetArns")]
    public IReadOnlyList<string>? RemoveSubnetArns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Options")]
    public VpcOptions? Options { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpcAttachmentsRequestUpdateVpcAttachment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddSubnetArns.ValueEquals(other.AddSubnetArns)
            && RemoveSubnetArns.ValueEquals(other.RemoveSubnetArns)
            && Options.ValueEquals(other.Options)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddSubnetArns);
        hash.AddValue(RemoveSubnetArns);
        hash.AddValue(Options);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
