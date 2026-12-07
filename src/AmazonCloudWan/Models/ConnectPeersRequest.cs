using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record ConnectPeersRequest
{
    /// <summary>
    /// The ID of the connection attachment.
    /// </summary>
    [JsonPropertyName("ConnectAttachmentId")]
    public required string ConnectAttachmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A Connect peer core network address. This only applies only when the protocol is GRE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkAddress")]
    public string? CoreNetworkAddress { get; init; }

    /// <summary>
    /// The Connect peer address.
    /// </summary>
    [JsonPropertyName("PeerAddress")]
    public required string PeerAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BgpOptions")]
    public BgpOptions? BgpOptions { get; init; }

    /// <summary>
    /// The inside IP addresses used for BGP peering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InsideCidrBlocks")]
    public IReadOnlyList<string>? InsideCidrBlocks { get; init; }

    /// <summary>
    /// The tags associated with the peer request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The client token associated with the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The subnet ARN for the Connect peer. This only applies only when the protocol is NO_ENCAP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetArn")]
    public string? SubnetArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectPeersRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectAttachmentId.ValueEquals(other.ConnectAttachmentId)
            && CoreNetworkAddress.ValueEquals(other.CoreNetworkAddress)
            && PeerAddress.ValueEquals(other.PeerAddress)
            && BgpOptions.ValueEquals(other.BgpOptions)
            && InsideCidrBlocks.ValueEquals(other.InsideCidrBlocks)
            && Tags.ValueEquals(other.Tags)
            && ClientToken.ValueEquals(other.ClientToken)
            && SubnetArn.ValueEquals(other.SubnetArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectAttachmentId);
        hash.AddValue(CoreNetworkAddress);
        hash.AddValue(PeerAddress);
        hash.AddValue(BgpOptions);
        hash.AddValue(InsideCidrBlocks);
        hash.AddValue(Tags);
        hash.AddValue(ClientToken);
        hash.AddValue(SubnetArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
