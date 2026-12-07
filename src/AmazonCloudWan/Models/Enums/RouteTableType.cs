using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The route table type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RouteTableType>))]
public sealed class RouteTableType : OpenStringEnum<RouteTableType>
{
    private RouteTableType(string value) : base(value)
    {
    }

    public static readonly RouteTableType TransitGatewayRouteTable = new("TRANSIT_GATEWAY_ROUTE_TABLE");

    public static readonly RouteTableType CoreNetworkSegment = new("CORE_NETWORK_SEGMENT");

    public static readonly RouteTableType NetworkFunctionGroup = new("NETWORK_FUNCTION_GROUP");

    public TResult Match<TResult>(Func<TResult> onTransitGatewayRouteTable,
        Func<TResult> onCoreNetworkSegment,
        Func<TResult> onNetworkFunctionGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TransitGatewayRouteTable => onTransitGatewayRouteTable(),
            _ when this == CoreNetworkSegment => onCoreNetworkSegment(),
            _ when this == NetworkFunctionGroup => onNetworkFunctionGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onTransitGatewayRouteTable,
        Action onCoreNetworkSegment,
        Action onNetworkFunctionGroup,
        Action<string> otherwise)
    {
        if (this == TransitGatewayRouteTable) onTransitGatewayRouteTable();
        else if (this == CoreNetworkSegment) onCoreNetworkSegment();
        else if (this == NetworkFunctionGroup) onNetworkFunctionGroup();
        else otherwise(Value);
    }
}
