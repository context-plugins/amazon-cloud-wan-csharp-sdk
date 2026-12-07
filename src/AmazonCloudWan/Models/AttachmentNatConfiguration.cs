using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record AttachmentNatConfiguration
{
    /// <summary>
    /// The ID of the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentId")]
    public string? AttachmentId { get; init; }

    /// <summary>
    /// The state of NAT gateway support on the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGatewaySupport")]
    public NatGatewaySupportAttachmentNatConfiguration? NatGatewaySupport { get; init; }

    /// <summary>
    /// Indicates whether the core network installs system routes for the NAT CIDR blocks of the attachment's NAT rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatSystemRouteSupport")]
    public bool? NatSystemRouteSupport { get; init; }

    /// <summary>
    /// The NAT rules of the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGatewayRules")]
    public IReadOnlyList<NatRule>? NatGatewayRules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttachmentNatConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AttachmentId.ValueEquals(other.AttachmentId)
            && NatGatewaySupport.ValueEquals(other.NatGatewaySupport)
            && NatSystemRouteSupport.ValueEquals(other.NatSystemRouteSupport)
            && NatGatewayRules.ValueEquals(other.NatGatewayRules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AttachmentId);
        hash.AddValue(NatGatewaySupport);
        hash.AddValue(NatSystemRouteSupport);
        hash.AddValue(NatGatewayRules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
