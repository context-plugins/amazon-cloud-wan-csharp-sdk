using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The status of the core network change event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCoreNetworkChangeEvent>))]
public sealed class StatusCoreNetworkChangeEvent : OpenStringEnum<StatusCoreNetworkChangeEvent>
{
    private StatusCoreNetworkChangeEvent(string value) : base(value)
    {
    }

    public static readonly StatusCoreNetworkChangeEvent NotStarted = new("NOT_STARTED");

    public static readonly StatusCoreNetworkChangeEvent InProgress = new("IN_PROGRESS");

    public static readonly StatusCoreNetworkChangeEvent Complete = new("COMPLETE");

    public static readonly StatusCoreNetworkChangeEvent Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onNotStarted,
        Func<TResult> onInProgress,
        Func<TResult> onComplete,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotStarted => onNotStarted(),
            _ when this == InProgress => onInProgress(),
            _ when this == Complete => onComplete(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotStarted,
        Action onInProgress,
        Action onComplete,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == NotStarted) onNotStarted();
        else if (this == InProgress) onInProgress();
        else if (this == Complete) onComplete();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
