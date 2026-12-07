using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeGlobalNetworksNetworkRoutesRequest>))]
public sealed class TypeGlobalNetworksNetworkRoutesRequest : OpenStringEnum<TypeGlobalNetworksNetworkRoutesRequest>
{
    private TypeGlobalNetworksNetworkRoutesRequest(string value) : base(value)
    {
    }

    public static readonly TypeGlobalNetworksNetworkRoutesRequest Propagated = new("PROPAGATED");

    public static readonly TypeGlobalNetworksNetworkRoutesRequest Static = new("STATIC");

    public static readonly TypeGlobalNetworksNetworkRoutesRequest System = new("SYSTEM");

    public TResult Match<TResult>(Func<TResult> onPropagated,
        Func<TResult> onStatic,
        Func<TResult> onSystem,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Propagated => onPropagated(),
            _ when this == Static => onStatic(),
            _ when this == System => onSystem(),
            _ => otherwise(Value)
        };

    public void Match(Action onPropagated, Action onStatic, Action onSystem, Action<string> otherwise)
    {
        if (this == Propagated) onPropagated();
        else if (this == Static) onStatic();
        else if (this == System) onSystem();
        else otherwise(Value);
    }
}
