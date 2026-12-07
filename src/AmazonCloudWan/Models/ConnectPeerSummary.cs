using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record ConnectPeerSummary
{
    /// <summary>
    /// The ID of a core network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkId")]
    public string? CoreNetworkId { get; init; }

    /// <summary>
    /// The ID of a Connect peer attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectAttachmentId")]
    public string? ConnectAttachmentId { get; init; }

    /// <summary>
    /// The ID of a Connect peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectPeerId")]
    public string? ConnectPeerId { get; init; }

    /// <summary>
    /// The Region where the edge is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EdgeLocation")]
    public string? EdgeLocation { get; init; }

    /// <summary>
    /// The state of a Connect peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectPeerState")]
    public ConnectPeerState? ConnectPeerState { get; init; }

    /// <summary>
    /// The timestamp when a Connect peer was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The list of key-value tags associated with the Connect peer summary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The subnet ARN for the Connect peer summary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetArn")]
    public string? SubnetArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectPeerSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CoreNetworkId.ValueEquals(other.CoreNetworkId)
            && ConnectAttachmentId.ValueEquals(other.ConnectAttachmentId)
            && ConnectPeerId.ValueEquals(other.ConnectPeerId)
            && EdgeLocation.ValueEquals(other.EdgeLocation)
            && ConnectPeerState.ValueEquals(other.ConnectPeerState)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Tags.ValueEquals(other.Tags)
            && SubnetArn.ValueEquals(other.SubnetArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CoreNetworkId);
        hash.AddValue(ConnectAttachmentId);
        hash.AddValue(ConnectPeerId);
        hash.AddValue(EdgeLocation);
        hash.AddValue(ConnectPeerState);
        hash.AddValue(CreatedAt);
        hash.AddValue(Tags);
        hash.AddValue(SubnetArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
