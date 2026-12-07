using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AttachmentTypeListAttachments>))]
public sealed class AttachmentTypeListAttachments : OpenStringEnum<AttachmentTypeListAttachments>
{
    private AttachmentTypeListAttachments(string value) : base(value)
    {
    }

    public static readonly AttachmentTypeListAttachments Connect = new("CONNECT");

    public static readonly AttachmentTypeListAttachments SiteToSiteVpn = new("SITE_TO_SITE_VPN");

    public static readonly AttachmentTypeListAttachments Vpc = new("VPC");

    public static readonly AttachmentTypeListAttachments DirectConnectGateway = new("DIRECT_CONNECT_GATEWAY");

    public static readonly AttachmentTypeListAttachments TransitGatewayRouteTable = new("TRANSIT_GATEWAY_ROUTE_TABLE");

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
