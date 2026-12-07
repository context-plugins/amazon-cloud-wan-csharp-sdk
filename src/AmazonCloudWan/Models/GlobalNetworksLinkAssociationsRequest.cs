using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record GlobalNetworksLinkAssociationsRequest
{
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
    [JsonPropertyName("LinkId")]
    public required string LinkId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
