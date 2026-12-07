using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// Specifies whether to enable NAT gateway support on the Site-to-Site VPN attachment. To enable NAT gateway support, you must also specify at least one NAT rule. If you don't specify a value, NAT gateway support is disabled. Only the core network owner can configure NAT on an attachment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NatGatewaySupportSiteToSiteVpnAttachmentsRequest>))]
public sealed class NatGatewaySupportSiteToSiteVpnAttachmentsRequest : OpenStringEnum<NatGatewaySupportSiteToSiteVpnAttachmentsRequest>
{
    private NatGatewaySupportSiteToSiteVpnAttachmentsRequest(string value) : base(value)
    {
    }

    public static readonly NatGatewaySupportSiteToSiteVpnAttachmentsRequest Enable = new("ENABLE");

    public static readonly NatGatewaySupportSiteToSiteVpnAttachmentsRequest Disable = new("DISABLE");

    public TResult Match<TResult>(Func<TResult> onEnable, Func<TResult> onDisable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enable => onEnable(),
            _ when this == Disable => onDisable(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnable, Action onDisable, Action<string> otherwise)
    {
        if (this == Enable) onEnable();
        else if (this == Disable) onDisable();
        else otherwise(Value);
    }
}
