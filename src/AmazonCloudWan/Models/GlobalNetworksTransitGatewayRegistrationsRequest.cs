using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record GlobalNetworksTransitGatewayRegistrationsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the transit gateway.
    /// </summary>
    [JsonPropertyName("TransitGatewayArn")]
    public required string TransitGatewayArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
