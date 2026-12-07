using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record NetworkResource
{
    /// <summary>
    /// The ARN of the gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegisteredGatewayArn")]
    public string? RegisteredGatewayArn { get; init; }

    /// <summary>
    /// The ID of a core network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkId")]
    public string? CoreNetworkId { get; init; }

    /// <summary>
    /// The Amazon Web Services Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwsRegion")]
    public string? AwsRegion { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The resource type. The following are the supported resource types for Direct Connect: dxcon dx-gateway dx-vif The following are the supported resource types for Network Manager: attachment connect-peer connection core-network device link peering site The following are the supported resource types for Amazon VPC: customer-gateway transit-gateway transit-gateway-attachment transit-gateway-connect-peer transit-gateway-route-table vpn-connection
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceType")]
    public string? ResourceType { get; init; }

    /// <summary>
    /// The ID of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceId")]
    public string? ResourceId { get; init; }

    /// <summary>
    /// The ARN of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceArn")]
    public string? ResourceArn { get; init; }

    /// <summary>
    /// Information about the resource, in JSON format. Network Manager gets this information by describing the resource using its Describe API call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Definition")]
    public string? Definition { get; init; }

    /// <summary>
    /// The time that the resource definition was retrieved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefinitionTimestamp")]
    public DateTimeOffset? DefinitionTimestamp { get; init; }

    /// <summary>
    /// The tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The resource metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkResource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RegisteredGatewayArn.ValueEquals(other.RegisteredGatewayArn)
            && CoreNetworkId.ValueEquals(other.CoreNetworkId)
            && AwsRegion.ValueEquals(other.AwsRegion)
            && AccountId.ValueEquals(other.AccountId)
            && ResourceType.ValueEquals(other.ResourceType)
            && ResourceId.ValueEquals(other.ResourceId)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && Definition.ValueEquals(other.Definition)
            && DefinitionTimestamp.ValueEquals(other.DefinitionTimestamp)
            && Tags.ValueEquals(other.Tags)
            && Metadata.ValueEquals(other.Metadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RegisteredGatewayArn);
        hash.AddValue(CoreNetworkId);
        hash.AddValue(AwsRegion);
        hash.AddValue(AccountId);
        hash.AddValue(ResourceType);
        hash.AddValue(ResourceId);
        hash.AddValue(ResourceArn);
        hash.AddValue(Definition);
        hash.AddValue(DefinitionTimestamp);
        hash.AddValue(Tags);
        hash.AddValue(Metadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
