using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record AttachmentRoutingPolicyAssociationSummary
{
    /// <summary>
    /// The ID of the attachment associated with the routing policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentId")]
    public string? AttachmentId { get; init; }

    /// <summary>
    /// The list of routing policies that are pending association with the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingRoutingPolicies")]
    public IReadOnlyList<string>? PendingRoutingPolicies { get; init; }

    /// <summary>
    /// The list of routing policies currently associated with the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedRoutingPolicies")]
    public IReadOnlyList<string>? AssociatedRoutingPolicies { get; init; }

    /// <summary>
    /// The routing policy label associated with the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingPolicyLabel")]
    public string? RoutingPolicyLabel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttachmentRoutingPolicyAssociationSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AttachmentId.ValueEquals(other.AttachmentId)
            && PendingRoutingPolicies.ValueEquals(other.PendingRoutingPolicies)
            && AssociatedRoutingPolicies.ValueEquals(other.AssociatedRoutingPolicies)
            && RoutingPolicyLabel.ValueEquals(other.RoutingPolicyLabel)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AttachmentId);
        hash.AddValue(PendingRoutingPolicies);
        hash.AddValue(AssociatedRoutingPolicies);
        hash.AddValue(RoutingPolicyLabel);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
