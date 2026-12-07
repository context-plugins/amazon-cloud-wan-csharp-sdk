using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AliasGetCoreNetworkPolicy>))]
public sealed class AliasGetCoreNetworkPolicy : OpenStringEnum<AliasGetCoreNetworkPolicy>
{
    private AliasGetCoreNetworkPolicy(string value) : base(value)
    {
    }

    public static readonly AliasGetCoreNetworkPolicy Live = new("LIVE");

    public static readonly AliasGetCoreNetworkPolicy Latest = new("LATEST");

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
