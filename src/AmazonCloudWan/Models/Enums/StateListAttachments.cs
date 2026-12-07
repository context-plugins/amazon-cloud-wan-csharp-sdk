using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StateListAttachments>))]
public sealed class StateListAttachments : OpenStringEnum<StateListAttachments>
{
    private StateListAttachments(string value) : base(value)
    {
    }

    public static readonly StateListAttachments Rejected = new("REJECTED");

    public static readonly StateListAttachments PendingAttachmentAcceptance = new("PENDING_ATTACHMENT_ACCEPTANCE");

    public static readonly StateListAttachments Creating = new("CREATING");

    public static readonly StateListAttachments Failed = new("FAILED");

    public static readonly StateListAttachments Available = new("AVAILABLE");

    public static readonly StateListAttachments Updating = new("UPDATING");

    public static readonly StateListAttachments PendingNetworkUpdate = new("PENDING_NETWORK_UPDATE");

    public static readonly StateListAttachments PendingTagAcceptance = new("PENDING_TAG_ACCEPTANCE");

    public static readonly StateListAttachments Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onRejected,
        Func<TResult> onPendingAttachmentAcceptance,
        Func<TResult> onCreating,
        Func<TResult> onFailed,
        Func<TResult> onAvailable,
        Func<TResult> onUpdating,
        Func<TResult> onPendingNetworkUpdate,
        Func<TResult> onPendingTagAcceptance,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rejected => onRejected(),
            _ when this == PendingAttachmentAcceptance => onPendingAttachmentAcceptance(),
            _ when this == Creating => onCreating(),
            _ when this == Failed => onFailed(),
            _ when this == Available => onAvailable(),
            _ when this == Updating => onUpdating(),
            _ when this == PendingNetworkUpdate => onPendingNetworkUpdate(),
            _ when this == PendingTagAcceptance => onPendingTagAcceptance(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onRejected,
        Action onPendingAttachmentAcceptance,
        Action onCreating,
        Action onFailed,
        Action onAvailable,
        Action onUpdating,
        Action onPendingNetworkUpdate,
        Action onPendingTagAcceptance,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Rejected) onRejected();
        else if (this == PendingAttachmentAcceptance) onPendingAttachmentAcceptance();
        else if (this == Creating) onCreating();
        else if (this == Failed) onFailed();
        else if (this == Available) onAvailable();
        else if (this == Updating) onUpdating();
        else if (this == PendingNetworkUpdate) onPendingNetworkUpdate();
        else if (this == PendingTagAcceptance) onPendingTagAcceptance();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
