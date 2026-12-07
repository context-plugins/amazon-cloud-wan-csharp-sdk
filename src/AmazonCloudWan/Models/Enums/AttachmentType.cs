using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The type of attachment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttachmentType>))]
public sealed class AttachmentType : OpenStringEnum<AttachmentType>
{
    private AttachmentType(string value) : base(value)
    {
    }

    public static readonly AttachmentType Connect = new("CONNECT");

    public static readonly AttachmentType SiteToSiteVpn = new("SITE_TO_SITE_VPN");

    public static readonly AttachmentType Vpc = new("VPC");

    public static readonly AttachmentType DirectConnectGateway = new("DIRECT_CONNECT_GATEWAY");

    public static readonly AttachmentType TransitGatewayRouteTable = new("TRANSIT_GATEWAY_ROUTE_TABLE");

    public TResult Match<TResult>(Func<TResult> onConnect,
        Func<TResult> onSiteToSiteVpn,
        Func<TResult> onVpc,
        Func<TResult> onDirectConnectGateway,
        Func<TResult> onTransitGatewayRouteTable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Connect => onConnect(),
            _ when this == SiteToSiteVpn => onSiteToSiteVpn(),
            _ when this == Vpc => onVpc(),
            _ when this == DirectConnectGateway => onDirectConnectGateway(),
            _ when this == TransitGatewayRouteTable => onTransitGatewayRouteTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onConnect,
        Action onSiteToSiteVpn,
        Action onVpc,
        Action onDirectConnectGateway,
        Action onTransitGatewayRouteTable,
        Action<string> otherwise)
    {
        if (this == Connect) onConnect();
        else if (this == SiteToSiteVpn) onSiteToSiteVpn();
        else if (this == Vpc) onVpc();
        else if (this == DirectConnectGateway) onDirectConnectGateway();
        else if (this == TransitGatewayRouteTable) onTransitGatewayRouteTable();
        else otherwise(Value);
    }
}
