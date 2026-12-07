using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The status of the route analysis.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusRouteAnalysis>))]
public sealed class StatusRouteAnalysis : OpenStringEnum<StatusRouteAnalysis>
{
    private StatusRouteAnalysis(string value) : base(value)
    {
    }

    public static readonly StatusRouteAnalysis Running = new("RUNNING");

    public static readonly StatusRouteAnalysis Completed = new("COMPLETED");

    public static readonly StatusRouteAnalysis Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onRunning,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning, Action onCompleted, Action onFailed, Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
