using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record CoreNetworkPolicy
{
    /// <summary>
    /// The ID of a core network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkId")]
    public string? CoreNetworkId { get; init; }

    /// <summary>
    /// The ID of the policy version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyVersionId")]
    public int? PolicyVersionId { get; init; }

    /// <summary>
    /// Whether a core network policy is the current LIVE policy or the most recently submitted policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Alias")]
    public Alias? Alias { get; init; }

    /// <summary>
    /// The description of a core network policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The timestamp when a core network policy was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The state of a core network policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChangeSetState")]
    public ChangeSetState? ChangeSetState { get; init; }

    /// <summary>
    /// Describes any errors in a core network policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyErrors")]
    public IReadOnlyList<CoreNetworkPolicyError>? PolicyErrors { get; init; }

    /// <summary>
    /// Describes a core network policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyDocument")]
    public string? PolicyDocument { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CoreNetworkPolicy? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CoreNetworkId.ValueEquals(other.CoreNetworkId)
            && PolicyVersionId.ValueEquals(other.PolicyVersionId)
            && Alias.ValueEquals(other.Alias)
            && Description.ValueEquals(other.Description)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ChangeSetState.ValueEquals(other.ChangeSetState)
            && PolicyErrors.ValueEquals(other.PolicyErrors)
            && PolicyDocument.ValueEquals(other.PolicyDocument)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CoreNetworkId);
        hash.AddValue(PolicyVersionId);
        hash.AddValue(Alias);
        hash.AddValue(Description);
        hash.AddValue(CreatedAt);
        hash.AddValue(ChangeSetState);
        hash.AddValue(PolicyErrors);
        hash.AddValue(PolicyDocument);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
