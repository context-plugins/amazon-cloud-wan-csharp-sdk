using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The reason code. Available only if a connection is not found. BLACKHOLE_ROUTE_FOR_DESTINATION_FOUND - Found a black hole route with the destination CIDR block. CYCLIC_PATH_DETECTED - Found the same resource multiple times while traversing the path. INACTIVE_ROUTE_FOR_DESTINATION_FOUND - Found an inactive route with the destination CIDR block. MAX_HOPS_EXCEEDED - Analysis exceeded 64 hops without finding the destination. ROUTE_NOT_FOUND - Cannot find a route table with the destination CIDR block. TGW_ATTACH_ARN_NO_MATCH - Found an attachment, but not with the correct destination ARN. TGW_ATTACH
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonCode>))]
public sealed class ReasonCode : OpenStringEnum<ReasonCode>
{
    private ReasonCode(string value) : base(value)
    {
    }

    public static readonly ReasonCode TransitGatewayAttachmentNotFound = new("TRANSIT_GATEWAY_ATTACHMENT_NOT_FOUND");

    public static readonly ReasonCode TransitGatewayAttachmentNotInTransitGateway = new(
        "TRANSIT_GATEWAY_ATTACHMENT_NOT_IN_TRANSIT_GATEWAY");

    public static readonly ReasonCode CyclicPathDetected = new("CYCLIC_PATH_DETECTED");

    public static readonly ReasonCode TransitGatewayAttachmentStableRouteTableNotFound = new(
        "TRANSIT_GATEWAY_ATTACHMENT_STABLE_ROUTE_TABLE_NOT_FOUND");

    public static readonly ReasonCode RouteNotFound = new("ROUTE_NOT_FOUND");

    public static readonly ReasonCode BlackholeRouteForDestinationFound = new("BLACKHOLE_ROUTE_FOR_DESTINATION_FOUND");

    public static readonly ReasonCode InactiveRouteForDestinationFound = new("INACTIVE_ROUTE_FOR_DESTINATION_FOUND");

    public static readonly ReasonCode TransitGatewayAttachmentAttachArnNoMatch = new(
        "TRANSIT_GATEWAY_ATTACHMENT_ATTACH_ARN_NO_MATCH");

    public static readonly ReasonCode MaxHopsExceeded = new("MAX_HOPS_EXCEEDED");

    public static readonly ReasonCode PossibleMiddlebox = new("POSSIBLE_MIDDLEBOX");

    public static readonly ReasonCode NoDestinationArnProvided = new("NO_DESTINATION_ARN_PROVIDED");

    public TResult Match<TResult>(Func<TResult> onTransitGatewayAttachmentNotFound,
        Func<TResult> onTransitGatewayAttachmentNotInTransitGateway,
        Func<TResult> onCyclicPathDetected,
        Func<TResult> onTransitGatewayAttachmentStableRouteTableNotFound,
        Func<TResult> onRouteNotFound,
        Func<TResult> onBlackholeRouteForDestinationFound,
        Func<TResult> onInactiveRouteForDestinationFound,
        Func<TResult> onTransitGatewayAttachmentAttachArnNoMatch,
        Func<TResult> onMaxHopsExceeded,
        Func<TResult> onPossibleMiddlebox,
        Func<TResult> onNoDestinationArnProvided,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TransitGatewayAttachmentNotFound => onTransitGatewayAttachmentNotFound(),
            _ when this ==
                TransitGatewayAttachmentNotInTransitGateway => onTransitGatewayAttachmentNotInTransitGateway(),
            _ when this == CyclicPathDetected => onCyclicPathDetected(),
            _ when this ==
                TransitGatewayAttachmentStableRouteTableNotFound => onTransitGatewayAttachmentStableRouteTableNotFound(),
            _ when this == RouteNotFound => onRouteNotFound(),
            _ when this == BlackholeRouteForDestinationFound => onBlackholeRouteForDestinationFound(),
            _ when this == InactiveRouteForDestinationFound => onInactiveRouteForDestinationFound(),
            _ when this == TransitGatewayAttachmentAttachArnNoMatch => onTransitGatewayAttachmentAttachArnNoMatch(),
            _ when this == MaxHopsExceeded => onMaxHopsExceeded(),
            _ when this == PossibleMiddlebox => onPossibleMiddlebox(),
            _ when this == NoDestinationArnProvided => onNoDestinationArnProvided(),
            _ => otherwise(Value)
        };

    public void Match(Action onTransitGatewayAttachmentNotFound,
        Action onTransitGatewayAttachmentNotInTransitGateway,
        Action onCyclicPathDetected,
        Action onTransitGatewayAttachmentStableRouteTableNotFound,
        Action onRouteNotFound,
        Action onBlackholeRouteForDestinationFound,
        Action onInactiveRouteForDestinationFound,
        Action onTransitGatewayAttachmentAttachArnNoMatch,
        Action onMaxHopsExceeded,
        Action onPossibleMiddlebox,
        Action onNoDestinationArnProvided,
        Action<string> otherwise)
    {
        if (this == TransitGatewayAttachmentNotFound) onTransitGatewayAttachmentNotFound();
        else if (this == TransitGatewayAttachmentNotInTransitGateway) onTransitGatewayAttachmentNotInTransitGateway();
        else if (this == CyclicPathDetected) onCyclicPathDetected();
        else if (this ==
            TransitGatewayAttachmentStableRouteTableNotFound) onTransitGatewayAttachmentStableRouteTableNotFound();
        else if (this == RouteNotFound) onRouteNotFound();
        else if (this == BlackholeRouteForDestinationFound) onBlackholeRouteForDestinationFound();
        else if (this == InactiveRouteForDestinationFound) onInactiveRouteForDestinationFound();
        else if (this == TransitGatewayAttachmentAttachArnNoMatch) onTransitGatewayAttachmentAttachArnNoMatch();
        else if (this == MaxHopsExceeded) onMaxHopsExceeded();
        else if (this == PossibleMiddlebox) onPossibleMiddlebox();
        else if (this == NoDestinationArnProvided) onNoDestinationArnProvided();
        else otherwise(Value);
    }
}
