using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StateGlobalNetworksNetworkRoutesRequest>))]
public sealed class StateGlobalNetworksNetworkRoutesRequest : OpenStringEnum<StateGlobalNetworksNetworkRoutesRequest>
{
    private StateGlobalNetworksNetworkRoutesRequest(string value) : base(value)
    {
    }

    public static readonly StateGlobalNetworksNetworkRoutesRequest Active = new("ACTIVE");

    public static readonly StateGlobalNetworksNetworkRoutesRequest Blackhole = new("BLACKHOLE");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onBlackhole, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Blackhole => onBlackhole(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onBlackhole, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Blackhole) onBlackhole();
        else otherwise(Value);
    }
}
