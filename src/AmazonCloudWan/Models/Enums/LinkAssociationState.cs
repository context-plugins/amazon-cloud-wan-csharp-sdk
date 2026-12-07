using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The state of the association.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LinkAssociationState>))]
public sealed class LinkAssociationState : OpenStringEnum<LinkAssociationState>
{
    private LinkAssociationState(string value) : base(value)
    {
    }

    public static readonly LinkAssociationState Pending = new("PENDING");

    public static readonly LinkAssociationState Available = new("AVAILABLE");

    public static readonly LinkAssociationState Deleting = new("DELETING");

    public static readonly LinkAssociationState Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onAvailable,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
