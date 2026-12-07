using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record ConnectPeerConfiguration
{
    /// <summary>
    /// The IP address of a core network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkAddress")]
    public string? CoreNetworkAddress { get; init; }

    /// <summary>
    /// The IP address of the Connect peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerAddress")]
    public string? PeerAddress { get; init; }

    /// <summary>
    /// The inside IP addresses used for a Connect peer configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InsideCidrBlocks")]
    public IReadOnlyList<string>? InsideCidrBlocks { get; init; }

    /// <summary>
    /// The protocol used for a Connect peer configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public Protocol? Protocol { get; init; }

    /// <summary>
    /// The Connect peer BGP configurations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BgpConfigurations")]
    public IReadOnlyList<ConnectPeerBgpConfiguration>? BgpConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectPeerConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CoreNetworkAddress.ValueEquals(other.CoreNetworkAddress)
            && PeerAddress.ValueEquals(other.PeerAddress)
            && InsideCidrBlocks.ValueEquals(other.InsideCidrBlocks)
            && Protocol.ValueEquals(other.Protocol)
            && BgpConfigurations.ValueEquals(other.BgpConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CoreNetworkAddress);
        hash.AddValue(PeerAddress);
        hash.AddValue(InsideCidrBlocks);
        hash.AddValue(Protocol);
        hash.AddValue(BgpConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
