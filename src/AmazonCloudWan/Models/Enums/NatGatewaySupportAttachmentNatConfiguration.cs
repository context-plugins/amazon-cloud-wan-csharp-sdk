using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The state of NAT gateway support on the attachment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NatGatewaySupportAttachmentNatConfiguration>))]
public sealed class NatGatewaySupportAttachmentNatConfiguration : OpenStringEnum<NatGatewaySupportAttachmentNatConfiguration>
{
    private NatGatewaySupportAttachmentNatConfiguration(string value) : base(value)
    {
    }

    public static readonly NatGatewaySupportAttachmentNatConfiguration Enabled = new("ENABLED");

    public static readonly NatGatewaySupportAttachmentNatConfiguration Enabling = new("ENABLING");

    public static readonly NatGatewaySupportAttachmentNatConfiguration Disabled = new("DISABLED");

    public static readonly NatGatewaySupportAttachmentNatConfiguration Disabling = new("DISABLING");

    public static readonly NatGatewaySupportAttachmentNatConfiguration PendingAttachmentAcceptance = new(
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
