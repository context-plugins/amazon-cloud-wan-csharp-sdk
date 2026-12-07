using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PeeringTypeListPeerings>))]
public sealed class PeeringTypeListPeerings : OpenStringEnum<PeeringTypeListPeerings>
{
    private PeeringTypeListPeerings(string value) : base(value)
    {
    }

    public static readonly PeeringTypeListPeerings TransitGateway = new("TRANSIT_GATEWAY");

    public TResult Match<TResult>(Func<TResult> onTransitGateway, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TransitGateway => onTransitGateway(),
            _ => otherwise(Value)
        };

    public void Match(Action onTransitGateway, Action<string> otherwise)
    {
        if (this == TransitGateway) onTransitGateway();
        else otherwise(Value);
    }
}
