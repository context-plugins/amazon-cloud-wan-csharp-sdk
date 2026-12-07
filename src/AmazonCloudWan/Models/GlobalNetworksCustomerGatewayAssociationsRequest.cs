using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record GlobalNetworksCustomerGatewayAssociationsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the customer gateway.
    /// </summary>
    [JsonPropertyName("CustomerGatewayArn")]
    public required string CustomerGatewayArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the device.
    /// </summary>
    [JsonPropertyName("DeviceId")]
    public required string DeviceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LinkId")]
    public string? LinkId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
