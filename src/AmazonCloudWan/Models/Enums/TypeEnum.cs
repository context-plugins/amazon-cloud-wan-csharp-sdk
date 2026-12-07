using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The connection type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Bgp = new("BGP");

    public static readonly TypeEnum Ipsec = new("IPSEC");

    public TResult Match<TResult>(Func<TResult> onBgp, Func<TResult> onIpsec, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Bgp => onBgp(),
            _ when this == Ipsec => onIpsec(),
            _ => otherwise(Value)
        };

    public void Match(Action onBgp, Action onIpsec, Action<string> otherwise)
    {
        if (this == Bgp) onBgp();
        else if (this == Ipsec) onIpsec();
        else otherwise(Value);
    }
}
