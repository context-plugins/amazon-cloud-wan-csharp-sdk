using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The protocol used for a Connect peer configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Protocol>))]
public sealed class Protocol : OpenStringEnum<Protocol>
{
    private Protocol(string value) : base(value)
    {
    }

    public static readonly Protocol Gre = new("GRE");

    public static readonly Protocol NoEncap = new("NO_ENCAP");

    public TResult Match<TResult>(Func<TResult> onGre, Func<TResult> onNoEncap, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Gre => onGre(),
            _ when this == NoEncap => onNoEncap(),
            _ => otherwise(Value)
        };

    public void Match(Action onGre, Action onNoEncap, Action<string> otherwise)
    {
        if (this == Gre) onGre();
        else if (this == NoEncap) onNoEncap();
        else otherwise(Value);
    }
}
