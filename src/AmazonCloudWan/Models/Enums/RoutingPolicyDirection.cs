using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The routing policy direction (inbound/outbound) in the core network change values.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoutingPolicyDirection>))]
public sealed class RoutingPolicyDirection : OpenStringEnum<RoutingPolicyDirection>
{
    private RoutingPolicyDirection(string value) : base(value)
    {
    }

    public static readonly RoutingPolicyDirection Inbound = new("inbound");

    public static readonly RoutingPolicyDirection Outbound = new("outbound");

    public TResult Match<TResult>(Func<TResult> onInbound, Func<TResult> onOutbound, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inbound => onInbound(),
            _ when this == Outbound => onOutbound(),
            _ => otherwise(Value)
        };

    public void Match(Action onInbound, Action onOutbound, Action<string> otherwise)
    {
        if (this == Inbound) onInbound();
        else if (this == Outbound) onOutbound();
        else otherwise(Value);
    }
}
