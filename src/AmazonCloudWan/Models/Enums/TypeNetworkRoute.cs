using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The route type. The possible values are PROPAGATED, STATIC, and SYSTEM. A SYSTEM route is installed by the core network for the NAT CIDR block of an attachment's NAT rule.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeNetworkRoute>))]
public sealed class TypeNetworkRoute : OpenStringEnum<TypeNetworkRoute>
{
    private TypeNetworkRoute(string value) : base(value)
    {
    }

    public static readonly TypeNetworkRoute Propagated = new("PROPAGATED");

    public static readonly TypeNetworkRoute Static = new("STATIC");

    public static readonly TypeNetworkRoute System = new("SYSTEM");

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
