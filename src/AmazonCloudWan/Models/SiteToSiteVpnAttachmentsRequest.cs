using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record SiteToSiteVpnAttachmentsRequest
{
    /// <summary>
    /// The ID of a core network where you're creating a site-to-site VPN attachment.
    /// </summary>
    [JsonPropertyName("CoreNetworkId")]
    public required string CoreNetworkId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN identifying the VPN attachment.
    /// </summary>
    [JsonPropertyName("VpnConnectionArn")]
    public required string VpnConnectionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The routing policy label to apply to the Site-to-Site VPN attachment for traffic routing decisions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingPolicyLabel")]
    public string? RoutingPolicyLabel { get; init; }

    /// <summary>
    /// Specifies whether to enable NAT gateway support on the Site-to-Site VPN attachment. To enable NAT gateway support, you must also specify at least one NAT rule. If you don't specify a value, NAT gateway support is disabled. Only the core network owner can configure NAT on an attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGatewaySupport")]
    public NatGatewaySupportSiteToSiteVpnAttachmentsRequest? NatGatewaySupport { get; init; }

    /// <summary>
    /// Specifies whether the core network installs system routes for the NAT CIDR blocks of the attachment's NAT rules. System routes have a route type of SYSTEM. NAT is applied to traffic whether or not this option is enabled. The default is true for VPN connections that use BGP and false for VPN connections that use static routing. If the VPN connection uses static routing, you must specify false or omit this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatSystemRouteSupport")]
    public bool? NatSystemRouteSupport { get; init; }

    /// <summary>
    /// The NAT rules for the Site-to-Site VPN attachment, up to 50 rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGatewayRules")]
    public IReadOnlyList<NatRuleRequest>? NatGatewayRules { get; init; }

    /// <summary>
    /// The tags associated with the request.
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SiteToSiteVpnAttachmentsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CoreNetworkId.ValueEquals(other.CoreNetworkId)
            && VpnConnectionArn.ValueEquals(other.VpnConnectionArn)
            && RoutingPolicyLabel.ValueEquals(other.RoutingPolicyLabel)
            && NatGatewaySupport.ValueEquals(other.NatGatewaySupport)
            && NatSystemRouteSupport.ValueEquals(other.NatSystemRouteSupport)
            && NatGatewayRules.ValueEquals(other.NatGatewayRules)
            && Tags.ValueEquals(other.Tags)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CoreNetworkId);
        hash.AddValue(VpnConnectionArn);
        hash.AddValue(RoutingPolicyLabel);
        hash.AddValue(NatGatewaySupport);
        hash.AddValue(NatSystemRouteSupport);
        hash.AddValue(NatGatewayRules);
        hash.AddValue(Tags);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
