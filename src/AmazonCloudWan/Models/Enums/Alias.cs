using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// Whether a core network policy is the current LIVE policy or the most recently submitted policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Alias>))]
public sealed class Alias : OpenStringEnum<Alias>
{
    private Alias(string value) : base(value)
    {
    }

    public static readonly Alias Live = new("LIVE");

    public static readonly Alias Latest = new("LATEST");

    public TResult Match<TResult>(Func<TResult> onLive, Func<TResult> onLatest, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Live => onLive(),
            _ when this == Latest => onLatest(),
            _ => otherwise(Value)
        };

    public void Match(Action onLive, Action onLatest, Action<string> otherwise)
    {
        if (this == Live) onLive();
        else if (this == Latest) onLatest();
        else otherwise(Value);
    }
}
