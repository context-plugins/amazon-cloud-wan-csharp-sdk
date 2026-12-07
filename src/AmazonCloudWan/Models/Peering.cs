using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record Peering
{
    /// <summary>
    /// The ID of the core network for the peering request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkId")]
    public string? CoreNetworkId { get; init; }

    /// <summary>
    /// The ARN of a core network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkArn")]
    public string? CoreNetworkArn { get; init; }

    /// <summary>
    /// The ID of the peering attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeeringId")]
    public string? PeeringId { get; init; }

    /// <summary>
    /// The ID of the account owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerAccountId")]
    public string? OwnerAccountId { get; init; }

    /// <summary>
    /// The type of peering. This will be TRANSIT_GATEWAY.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeeringType")]
    public PeeringType? PeeringType { get; init; }

    /// <summary>
    /// The current state of the peering connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StatePeering? State { get; init; }

    /// <summary>
    /// The edge location for the peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EdgeLocation")]
    public string? EdgeLocation { get; init; }

    /// <summary>
    /// The resource ARN of the peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceArn")]
    public string? ResourceArn { get; init; }

    /// <summary>
    /// The list of key-value tags associated with the peering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The timestamp when the attachment peer was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// Describes the error associated with the peering request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModificationErrors")]
    public IReadOnlyList<PeeringError>? LastModificationErrors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Peering? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CoreNetworkId.ValueEquals(other.CoreNetworkId)
            && CoreNetworkArn.ValueEquals(other.CoreNetworkArn)
            && PeeringId.ValueEquals(other.PeeringId)
            && OwnerAccountId.ValueEquals(other.OwnerAccountId)
            && PeeringType.ValueEquals(other.PeeringType)
            && State.ValueEquals(other.State)
            && EdgeLocation.ValueEquals(other.EdgeLocation)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && Tags.ValueEquals(other.Tags)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastModificationErrors.ValueEquals(other.LastModificationErrors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CoreNetworkId);
        hash.AddValue(CoreNetworkArn);
        hash.AddValue(PeeringId);
        hash.AddValue(OwnerAccountId);
        hash.AddValue(PeeringType);
        hash.AddValue(State);
        hash.AddValue(EdgeLocation);
        hash.AddValue(ResourceArn);
        hash.AddValue(Tags);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastModificationErrors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
