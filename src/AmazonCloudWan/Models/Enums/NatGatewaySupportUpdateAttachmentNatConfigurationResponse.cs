using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The state of NAT gateway support on the attachment. The transitional states ENABLING and DISABLING change to ENABLED or DISABLED after the update is applied. The state is PENDING_ATTACHMENT_ACCEPTANCE when NAT gateway support is enabled on an attachment that is pending acceptance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NatGatewaySupportUpdateAttachmentNatConfigurationResponse>))]
public sealed class NatGatewaySupportUpdateAttachmentNatConfigurationResponse : OpenStringEnum<NatGatewaySupportUpdateAttachmentNatConfigurationResponse>
{
    private NatGatewaySupportUpdateAttachmentNatConfigurationResponse(string value) : base(value)
    {
    }

    public static readonly NatGatewaySupportUpdateAttachmentNatConfigurationResponse Enabled = new("ENABLED");

    public static readonly NatGatewaySupportUpdateAttachmentNatConfigurationResponse Enabling = new("ENABLING");

    public static readonly NatGatewaySupportUpdateAttachmentNatConfigurationResponse Disabled = new("DISABLED");

    public static readonly NatGatewaySupportUpdateAttachmentNatConfigurationResponse Disabling = new("DISABLING");

    public static readonly NatGatewaySupportUpdateAttachmentNatConfigurationResponse PendingAttachmentAcceptance = new(
        "PENDING_ATTACHMENT_ACCEPTANCE");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onEnabling,
        Func<TResult> onDisabled,
        Func<TResult> onDisabling,
        Func<TResult> onPendingAttachmentAcceptance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Enabling => onEnabling(),
            _ when this == Disabled => onDisabled(),
            _ when this == Disabling => onDisabling(),
            _ when this == PendingAttachmentAcceptance => onPendingAttachmentAcceptance(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled,
        Action onEnabling,
        Action onDisabled,
        Action onDisabling,
        Action onPendingAttachmentAcceptance,
        Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Enabling) onEnabling();
        else if (this == Disabled) onDisabled();
        else if (this == Disabling) onDisabling();
        else if (this == PendingAttachmentAcceptance) onPendingAttachmentAcceptance();
        else otherwise(Value);
    }
}
