using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The state of the NAT rule. The possible values are the following: CREATING: The rule is being created. MODIFYING: The rule is being modified. DELETING: The rule is being deleted. ACTIVATING: NAT gateway support is being enabled, and the rule is being applied. ACTIVATED: NAT gateway support is enabled, and the rule is applied. DEACTIVATING: NAT gateway support is being disabled, and the rule is being removed from use. DEACTIVATED: NAT gateway support is disabled, and the rule isn't applied. FAILED: The attachment failed to be created, and the rule isn't applied. PENDING_ATTACHMENT_ACCEPTANCE: T
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateNatRule>))]
public sealed class StateNatRule : OpenStringEnum<StateNatRule>
{
    private StateNatRule(string value) : base(value)
    {
    }

    public static readonly StateNatRule Creating = new("CREATING");

    public static readonly StateNatRule Modifying = new("MODIFYING");

    public static readonly StateNatRule Deleting = new("DELETING");

    public static readonly StateNatRule Activated = new("ACTIVATED");

    public static readonly StateNatRule Activating = new("ACTIVATING");

    public static readonly StateNatRule Deactivated = new("DEACTIVATED");

    public static readonly StateNatRule Deactivating = new("DEACTIVATING");

    public static readonly StateNatRule Failed = new("FAILED");

    public static readonly StateNatRule PendingAttachmentAcceptance = new("PENDING_ATTACHMENT_ACCEPTANCE");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onModifying,
        Func<TResult> onDeleting,
        Func<TResult> onActivated,
        Func<TResult> onActivating,
        Func<TResult> onDeactivated,
        Func<TResult> onDeactivating,
        Func<TResult> onFailed,
        Func<TResult> onPendingAttachmentAcceptance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Modifying => onModifying(),
            _ when this == Deleting => onDeleting(),
            _ when this == Activated => onActivated(),
            _ when this == Activating => onActivating(),
            _ when this == Deactivated => onDeactivated(),
            _ when this == Deactivating => onDeactivating(),
            _ when this == Failed => onFailed(),
            _ when this == PendingAttachmentAcceptance => onPendingAttachmentAcceptance(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onModifying,
        Action onDeleting,
        Action onActivated,
        Action onActivating,
        Action onDeactivated,
        Action onDeactivating,
        Action onFailed,
        Action onPendingAttachmentAcceptance,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Modifying) onModifying();
        else if (this == Deleting) onDeleting();
        else if (this == Activated) onActivated();
        else if (this == Activating) onActivating();
        else if (this == Deactivated) onDeactivated();
        else if (this == Deactivating) onDeactivating();
        else if (this == Failed) onFailed();
        else if (this == PendingAttachmentAcceptance) onPendingAttachmentAcceptance();
        else otherwise(Value);
    }
}
