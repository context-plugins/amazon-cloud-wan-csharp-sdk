using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The state of NAT gateway support on the attachment. This is returned only to the core network owner for attachment types that support NAT.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NatGatewaySupport>))]
public sealed class NatGatewaySupport : OpenStringEnum<NatGatewaySupport>
{
    private NatGatewaySupport(string value) : base(value)
    {
    }

    public static readonly NatGatewaySupport Enabled = new("ENABLED");

    public static readonly NatGatewaySupport Enabling = new("ENABLING");

    public static readonly NatGatewaySupport Disabled = new("DISABLED");

    public static readonly NatGatewaySupport Disabling = new("DISABLING");

    public static readonly NatGatewaySupport PendingAttachmentAcceptance = new("PENDING_ATTACHMENT_ACCEPTANCE");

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
