using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StateListPeerings>))]
public sealed class StateListPeerings : OpenStringEnum<StateListPeerings>
{
    private StateListPeerings(string value) : base(value)
    {
    }

    public static readonly StateListPeerings Creating = new("CREATING");

    public static readonly StateListPeerings Failed = new("FAILED");

    public static readonly StateListPeerings Available = new("AVAILABLE");

    public static readonly StateListPeerings Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onFailed,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Failed => onFailed(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onFailed,
        Action onAvailable,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Failed) onFailed();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
