using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The error code for the attachment request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi>))]
public sealed class CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi : OpenStringEnum<CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi>
{
    private CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi(string value) : base(value)
    {
    }

    public static readonly CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi VpcNotFound = new("VPC_NOT_FOUND");

    public static readonly CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi SubnetNotFound = new(
        "SUBNET_NOT_FOUND");

    public static readonly CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi SubnetDuplicatedInAvailabilityZone = new(
        "SUBNET_DUPLICATED_IN_AVAILABILITY_ZONE");

    public static readonly CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi SubnetNoFreeAddresses = new(
        "SUBNET_NO_FREE_ADDRESSES");

    public static readonly CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi SubnetUnsupportedAvailabilityZone = new(
        "SUBNET_UNSUPPORTED_AVAILABILITY_ZONE");

    public static readonly CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi SubnetNoIpv6Cidrs = new(
        "SUBNET_NO_IPV6_CIDRS");

    public static readonly CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi SecurityGroupReferencingUnsupportedAvailabilityZone = new(
        "SECURITY_GROUP_REFERENCING_UNSUPPORTED_AVAILABILITY_ZONE");

    public static readonly CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi VpnConnectionNotFound = new(
        "VPN_CONNECTION_NOT_FOUND");

    public static readonly CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi MaximumNoEncapLimitExceeded = new(
        "MAXIMUM_NO_ENCAP_LIMIT_EXCEEDED");

    public static readonly CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi DirectConnectGatewayNotFound = new(
        "DIRECT_CONNECT_GATEWAY_NOT_FOUND");

    public static readonly CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi DirectConnectGatewayExistingAttachments = new(
        "DIRECT_CONNECT_GATEWAY_EXISTING_ATTACHMENTS");

    public static readonly CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi DirectConnectGatewayNoPrivateVif = new(
        "DIRECT_CONNECT_GATEWAY_NO_PRIVATE_VIF");

    public static readonly CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi VpnExistingAssociations = new(
        "VPN_EXISTING_ASSOCIATIONS");

    public static readonly CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi VpnStaticRoutesNatUnsupported = new(
        "VPN_STATIC_ROUTES_NAT_UNSUPPORTED");

    public static readonly CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi VpcUnsupportedFeatures = new(
        "VPC_UNSUPPORTED_FEATURES");

    public static readonly CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi DirectConnectGatewayTopologyRestrictions = new(
        "DIRECT_CONNECT_GATEWAY_TOPOLOGY_RESTRICTIONS");

    public static readonly CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi CreationFailed = new(
        "CREATION_FAILED");

    public static readonly CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi UpdateFailed = new("UPDATE_FAILED");

    public static readonly CodeAwsNetworkManagerDirectConnectGatewayAttachmentsApi DeletionFailed = new(
        "DELETION_FAILED");

    public TResult Match<TResult>(Func<TResult> onVpcNotFound,
        Func<TResult> onSubnetNotFound,
        Func<TResult> onSubnetDuplicatedInAvailabilityZone,
        Func<TResult> onSubnetNoFreeAddresses,
        Func<TResult> onSubnetUnsupportedAvailabilityZone,
        Func<TResult> onSubnetNoIpv6Cidrs,
        Func<TResult> onSecurityGroupReferencingUnsupportedAvailabilityZone,
        Func<TResult> onVpnConnectionNotFound,
        Func<TResult> onMaximumNoEncapLimitExceeded,
        Func<TResult> onDirectConnectGatewayNotFound,
        Func<TResult> onDirectConnectGatewayExistingAttachments,
        Func<TResult> onDirectConnectGatewayNoPrivateVif,
        Func<TResult> onVpnExistingAssociations,
        Func<TResult> onVpnStaticRoutesNatUnsupported,
        Func<TResult> onVpcUnsupportedFeatures,
        Func<TResult> onDirectConnectGatewayTopologyRestrictions,
        Func<TResult> onCreationFailed,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeletionFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VpcNotFound => onVpcNotFound(),
            _ when this == SubnetNotFound => onSubnetNotFound(),
            _ when this == SubnetDuplicatedInAvailabilityZone => onSubnetDuplicatedInAvailabilityZone(),
            _ when this == SubnetNoFreeAddresses => onSubnetNoFreeAddresses(),
            _ when this == SubnetUnsupportedAvailabilityZone => onSubnetUnsupportedAvailabilityZone(),
            _ when this == SubnetNoIpv6Cidrs => onSubnetNoIpv6Cidrs(),
            _ when this ==
                SecurityGroupReferencingUnsupportedAvailabilityZone => onSecurityGroupReferencingUnsupportedAvailabilityZone(),
            _ when this == VpnConnectionNotFound => onVpnConnectionNotFound(),
            _ when this == MaximumNoEncapLimitExceeded => onMaximumNoEncapLimitExceeded(),
            _ when this == DirectConnectGatewayNotFound => onDirectConnectGatewayNotFound(),
            _ when this == DirectConnectGatewayExistingAttachments => onDirectConnectGatewayExistingAttachments(),
            _ when this == DirectConnectGatewayNoPrivateVif => onDirectConnectGatewayNoPrivateVif(),
            _ when this == VpnExistingAssociations => onVpnExistingAssociations(),
            _ when this == VpnStaticRoutesNatUnsupported => onVpnStaticRoutesNatUnsupported(),
            _ when this == VpcUnsupportedFeatures => onVpcUnsupportedFeatures(),
            _ when this == DirectConnectGatewayTopologyRestrictions => onDirectConnectGatewayTopologyRestrictions(),
            _ when this == CreationFailed => onCreationFailed(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == DeletionFailed => onDeletionFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onVpcNotFound,
        Action onSubnetNotFound,
        Action onSubnetDuplicatedInAvailabilityZone,
        Action onSubnetNoFreeAddresses,
        Action onSubnetUnsupportedAvailabilityZone,
        Action onSubnetNoIpv6Cidrs,
        Action onSecurityGroupReferencingUnsupportedAvailabilityZone,
        Action onVpnConnectionNotFound,
        Action onMaximumNoEncapLimitExceeded,
        Action onDirectConnectGatewayNotFound,
        Action onDirectConnectGatewayExistingAttachments,
        Action onDirectConnectGatewayNoPrivateVif,
        Action onVpnExistingAssociations,
        Action onVpnStaticRoutesNatUnsupported,
        Action onVpcUnsupportedFeatures,
        Action onDirectConnectGatewayTopologyRestrictions,
        Action onCreationFailed,
        Action onUpdateFailed,
        Action onDeletionFailed,
        Action<string> otherwise)
    {
        if (this == VpcNotFound) onVpcNotFound();
        else if (this == SubnetNotFound) onSubnetNotFound();
        else if (this == SubnetDuplicatedInAvailabilityZone) onSubnetDuplicatedInAvailabilityZone();
        else if (this == SubnetNoFreeAddresses) onSubnetNoFreeAddresses();
        else if (this == SubnetUnsupportedAvailabilityZone) onSubnetUnsupportedAvailabilityZone();
        else if (this == SubnetNoIpv6Cidrs) onSubnetNoIpv6Cidrs();
        else if (this ==
            SecurityGroupReferencingUnsupportedAvailabilityZone) onSecurityGroupReferencingUnsupportedAvailabilityZone();
        else if (this == VpnConnectionNotFound) onVpnConnectionNotFound();
        else if (this == MaximumNoEncapLimitExceeded) onMaximumNoEncapLimitExceeded();
        else if (this == DirectConnectGatewayNotFound) onDirectConnectGatewayNotFound();
        else if (this == DirectConnectGatewayExistingAttachments) onDirectConnectGatewayExistingAttachments();
        else if (this == DirectConnectGatewayNoPrivateVif) onDirectConnectGatewayNoPrivateVif();
        else if (this == VpnExistingAssociations) onVpnExistingAssociations();
        else if (this == VpnStaticRoutesNatUnsupported) onVpnStaticRoutesNatUnsupported();
        else if (this == VpcUnsupportedFeatures) onVpcUnsupportedFeatures();
        else if (this == DirectConnectGatewayTopologyRestrictions) onDirectConnectGatewayTopologyRestrictions();
        else if (this == CreationFailed) onCreationFailed();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == DeletionFailed) onDeletionFailed();
        else otherwise(Value);
    }
}
