using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The protocol used for the attachment connection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolAwsNetworkManagerOperationsApi>))]
public sealed class ProtocolAwsNetworkManagerOperationsApi : OpenStringEnum<ProtocolAwsNetworkManagerOperationsApi>
{
    private ProtocolAwsNetworkManagerOperationsApi(string value) : base(value)
    {
    }

    public static readonly ProtocolAwsNetworkManagerOperationsApi Gre = new("GRE");

    public static readonly ProtocolAwsNetworkManagerOperationsApi NoEncap = new("NO_ENCAP");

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
