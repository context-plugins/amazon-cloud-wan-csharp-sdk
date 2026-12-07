using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// Specifies whether to enable NAT gateway support on the Direct Connect gateway attachment. To enable NAT gateway support, you must also specify at least one NAT rule. If you don't specify a value, NAT gateway support is disabled. Only the core network owner can configure NAT on an attachment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NatGatewaySupportDirectConnectGatewayAttachmentsRequest>))]
public sealed class NatGatewaySupportDirectConnectGatewayAttachmentsRequest : OpenStringEnum<NatGatewaySupportDirectConnectGatewayAttachmentsRequest>
{
    private NatGatewaySupportDirectConnectGatewayAttachmentsRequest(string value) : base(value)
    {
    }

    public static readonly NatGatewaySupportDirectConnectGatewayAttachmentsRequest Enable = new("ENABLE");

    public static readonly NatGatewaySupportDirectConnectGatewayAttachmentsRequest Disable = new("DISABLE");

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
