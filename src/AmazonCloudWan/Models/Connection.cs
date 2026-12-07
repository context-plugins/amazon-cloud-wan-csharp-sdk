using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record Connection
{
    /// <summary>
    /// The ID of the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionId")]
    public string? ConnectionId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionArn")]
    public string? ConnectionArn { get; init; }

    /// <summary>
    /// The ID of the global network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalNetworkId")]
    public string? GlobalNetworkId { get; init; }

    /// <summary>
    /// The ID of the first device in the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceId")]
    public string? DeviceId { get; init; }

    /// <summary>
    /// The ID of the second device in the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectedDeviceId")]
    public string? ConnectedDeviceId { get; init; }

    /// <summary>
    /// The ID of the link for the first device in the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LinkId")]
    public string? LinkId { get; init; }

    /// <summary>
    /// The ID of the link for the second device in the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectedLinkId")]
    public string? ConnectedLinkId { get; init; }

    /// <summary>
    /// The description of the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The date and time that the connection was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The state of the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAwsNetworkManagerConnectionsApi? State { get; init; }

    /// <summary>
    /// The tags for the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Connection? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectionId.ValueEquals(other.ConnectionId)
            && ConnectionArn.ValueEquals(other.ConnectionArn)
            && GlobalNetworkId.ValueEquals(other.GlobalNetworkId)
            && DeviceId.ValueEquals(other.DeviceId)
            && ConnectedDeviceId.ValueEquals(other.ConnectedDeviceId)
            && LinkId.ValueEquals(other.LinkId)
            && ConnectedLinkId.ValueEquals(other.ConnectedLinkId)
            && Description.ValueEquals(other.Description)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && State.ValueEquals(other.State)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectionId);
        hash.AddValue(ConnectionArn);
        hash.AddValue(GlobalNetworkId);
        hash.AddValue(DeviceId);
        hash.AddValue(ConnectedDeviceId);
        hash.AddValue(LinkId);
        hash.AddValue(ConnectedLinkId);
        hash.AddValue(Description);
        hash.AddValue(CreatedAt);
        hash.AddValue(State);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
