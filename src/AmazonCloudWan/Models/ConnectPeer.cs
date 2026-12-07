using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record ConnectPeer
{
    /// <summary>
    /// The ID of a core network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkId")]
    public string? CoreNetworkId { get; init; }

    /// <summary>
    /// The ID of the attachment to connect.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectAttachmentId")]
    public string? ConnectAttachmentId { get; init; }

    /// <summary>
    /// The ID of the Connect peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectPeerId")]
    public string? ConnectPeerId { get; init; }

    /// <summary>
    /// The Connect peer Regions where edges are located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EdgeLocation")]
    public string? EdgeLocation { get; init; }

    /// <summary>
    /// The state of the Connect peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAwsNetworkManagerConnectPeersApi? State { get; init; }

    /// <summary>
    /// The timestamp when the Connect peer was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Configuration")]
    public ConnectPeerConfiguration? Configuration { get; init; }

    /// <summary>
    /// The list of key-value tags associated with the Connect peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The subnet ARN for the Connect peer. This only applies only when the protocol is NO_ENCAP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetArn")]
    public string? SubnetArn { get; init; }

    /// <summary>
    /// Describes the error associated with the attachment request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModificationErrors")]
    public IReadOnlyList<ConnectPeerError>? LastModificationErrors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectPeer? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CoreNetworkId.ValueEquals(other.CoreNetworkId)
            && ConnectAttachmentId.ValueEquals(other.ConnectAttachmentId)
            && ConnectPeerId.ValueEquals(other.ConnectPeerId)
            && EdgeLocation.ValueEquals(other.EdgeLocation)
            && State.ValueEquals(other.State)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Configuration.ValueEquals(other.Configuration)
            && Tags.ValueEquals(other.Tags)
            && SubnetArn.ValueEquals(other.SubnetArn)
            && LastModificationErrors.ValueEquals(other.LastModificationErrors)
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
        hash.AddValue(State);
        hash.AddValue(CreatedAt);
        hash.AddValue(Configuration);
        hash.AddValue(Tags);
        hash.AddValue(SubnetArn);
        hash.AddValue(LastModificationErrors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
