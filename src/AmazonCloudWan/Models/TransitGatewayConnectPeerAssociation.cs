using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record TransitGatewayConnectPeerAssociation
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the transit gateway Connect peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayConnectPeerArn")]
    public string? TransitGatewayConnectPeerArn { get; init; }

    /// <summary>
    /// The ID of the global network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalNetworkId")]
    public string? GlobalNetworkId { get; init; }

    /// <summary>
    /// The ID of the device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceId")]
    public string? DeviceId { get; init; }

    /// <summary>
    /// The ID of the link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LinkId")]
    public string? LinkId { get; init; }

    /// <summary>
    /// The state of the association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAwsNetworkManagerTransitGatewayConnectPeerAssociationsApi? State { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
