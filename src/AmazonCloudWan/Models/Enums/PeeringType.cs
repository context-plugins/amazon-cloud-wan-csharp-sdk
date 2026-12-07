using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The type of peering. This will be TRANSIT_GATEWAY.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PeeringType>))]
public sealed class PeeringType : OpenStringEnum<PeeringType>
{
    private PeeringType(string value) : base(value)
    {
    }

    public static readonly PeeringType TransitGateway = new("TRANSIT_GATEWAY");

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
