using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record ConnectPeerBgpConfiguration
{
    /// <summary>
    /// The ASN of the Coret Network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkAsn")]
    public int? CoreNetworkAsn { get; init; }

    /// <summary>
    /// The ASN of the Connect peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerAsn")]
    public int? PeerAsn { get; init; }

    /// <summary>
    /// The address of a core network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkAddress")]
    public string? CoreNetworkAddress { get; init; }

    /// <summary>
    /// The address of a core network Connect peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerAddress")]
    public string? PeerAddress { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
