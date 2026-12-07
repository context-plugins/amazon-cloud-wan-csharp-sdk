using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// Specifies whether to enable or disable NAT gateway support on the attachment. When you disable NAT gateway support, the attachment keeps its NAT rules but doesn't apply them. To enable NAT gateway support, the attachment must have at least one NAT rule, either specified in this request or already configured on the attachment. If you omit this parameter, NAT gateway support is unchanged.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NatGatewaySupportAttachmentsNatConfigurationRequest>))]
public sealed class NatGatewaySupportAttachmentsNatConfigurationRequest : OpenStringEnum<NatGatewaySupportAttachmentsNatConfigurationRequest>
{
    private NatGatewaySupportAttachmentsNatConfigurationRequest(string value) : base(value)
    {
    }

    public static readonly NatGatewaySupportAttachmentsNatConfigurationRequest Enable = new("ENABLE");

    public static readonly NatGatewaySupportAttachmentsNatConfigurationRequest Disable = new("DISABLE");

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
