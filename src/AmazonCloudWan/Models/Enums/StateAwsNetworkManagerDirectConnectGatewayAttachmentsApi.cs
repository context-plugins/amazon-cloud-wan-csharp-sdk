using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The state of the attachment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAwsNetworkManagerDirectConnectGatewayAttachmentsApi>))]
public sealed class StateAwsNetworkManagerDirectConnectGatewayAttachmentsApi : OpenStringEnum<StateAwsNetworkManagerDirectConnectGatewayAttachmentsApi>
{
    private StateAwsNetworkManagerDirectConnectGatewayAttachmentsApi(string value) : base(value)
    {
    }

    public static readonly StateAwsNetworkManagerDirectConnectGatewayAttachmentsApi Rejected = new("REJECTED");

    public static readonly StateAwsNetworkManagerDirectConnectGatewayAttachmentsApi PendingAttachmentAcceptance = new(
        "PENDING_ATTACHMENT_ACCEPTANCE");

    public static readonly StateAwsNetworkManagerDirectConnectGatewayAttachmentsApi Creating = new("CREATING");

    public static readonly StateAwsNetworkManagerDirectConnectGatewayAttachmentsApi Failed = new("FAILED");

    public static readonly StateAwsNetworkManagerDirectConnectGatewayAttachmentsApi Available = new("AVAILABLE");

    public static readonly StateAwsNetworkManagerDirectConnectGatewayAttachmentsApi Updating = new("UPDATING");

    public static readonly StateAwsNetworkManagerDirectConnectGatewayAttachmentsApi PendingNetworkUpdate = new(
        "PENDING_NETWORK_UPDATE");

    public static readonly StateAwsNetworkManagerDirectConnectGatewayAttachmentsApi PendingTagAcceptance = new(
        "PENDING_TAG_ACCEPTANCE");

    public static readonly StateAwsNetworkManagerDirectConnectGatewayAttachmentsApi Deleting = new("DELETING");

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
