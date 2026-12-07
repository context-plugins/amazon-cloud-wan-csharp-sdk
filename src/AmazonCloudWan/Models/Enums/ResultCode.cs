using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The result of the analysis. If the status is NOT_CONNECTED, check the reason code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResultCode>))]
public sealed class ResultCode : OpenStringEnum<ResultCode>
{
    private ResultCode(string value) : base(value)
    {
    }

    public static readonly ResultCode Connected = new("CONNECTED");

    public static readonly ResultCode NotConnected = new("NOT_CONNECTED");

    public TResult Match<TResult>(Func<TResult> onConnected,
        Func<TResult> onNotConnected,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Connected => onConnected(),
            _ when this == NotConnected => onNotConnected(),
            _ => otherwise(Value)
        };

    public void Match(Action onConnected, Action onNotConnected, Action<string> otherwise)
    {
        if (this == Connected) onConnected();
        else if (this == NotConnected) onNotConnected();
        else otherwise(Value);
    }
}
