using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The error code for the Connect peer request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Code>))]
public sealed class Code : OpenStringEnum<Code>
{
    private Code(string value) : base(value)
    {
    }

    public static readonly Code EdgeLocationNoFreeIps = new("EDGE_LOCATION_NO_FREE_IPS");

    public static readonly Code EdgeLocationPeerDuplicate = new("EDGE_LOCATION_PEER_DUPLICATE");

    public static readonly Code SubnetNotFound = new("SUBNET_NOT_FOUND");

    public static readonly Code IpOutsideSubnetCidrRange = new("IP_OUTSIDE_SUBNET_CIDR_RANGE");

    public static readonly Code InvalidInsideCidrBlock = new("INVALID_INSIDE_CIDR_BLOCK");

    public static readonly Code NoAssociatedCidrBlock = new("NO_ASSOCIATED_CIDR_BLOCK");

    public static readonly Code CreationFailed = new("CREATION_FAILED");

    public static readonly Code DeletionFailed = new("DELETION_FAILED");

    public TResult Match<TResult>(Func<TResult> onEdgeLocationNoFreeIps,
        Func<TResult> onEdgeLocationPeerDuplicate,
        Func<TResult> onSubnetNotFound,
        Func<TResult> onIpOutsideSubnetCidrRange,
        Func<TResult> onInvalidInsideCidrBlock,
        Func<TResult> onNoAssociatedCidrBlock,
        Func<TResult> onCreationFailed,
        Func<TResult> onDeletionFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EdgeLocationNoFreeIps => onEdgeLocationNoFreeIps(),
            _ when this == EdgeLocationPeerDuplicate => onEdgeLocationPeerDuplicate(),
            _ when this == SubnetNotFound => onSubnetNotFound(),
            _ when this == IpOutsideSubnetCidrRange => onIpOutsideSubnetCidrRange(),
            _ when this == InvalidInsideCidrBlock => onInvalidInsideCidrBlock(),
            _ when this == NoAssociatedCidrBlock => onNoAssociatedCidrBlock(),
            _ when this == CreationFailed => onCreationFailed(),
            _ when this == DeletionFailed => onDeletionFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onEdgeLocationNoFreeIps,
        Action onEdgeLocationPeerDuplicate,
        Action onSubnetNotFound,
        Action onIpOutsideSubnetCidrRange,
        Action onInvalidInsideCidrBlock,
        Action onNoAssociatedCidrBlock,
        Action onCreationFailed,
        Action onDeletionFailed,
        Action<string> otherwise)
    {
        if (this == EdgeLocationNoFreeIps) onEdgeLocationNoFreeIps();
        else if (this == EdgeLocationPeerDuplicate) onEdgeLocationPeerDuplicate();
        else if (this == SubnetNotFound) onSubnetNotFound();
        else if (this == IpOutsideSubnetCidrRange) onIpOutsideSubnetCidrRange();
        else if (this == InvalidInsideCidrBlock) onInvalidInsideCidrBlock();
        else if (this == NoAssociatedCidrBlock) onNoAssociatedCidrBlock();
        else if (this == CreationFailed) onCreationFailed();
        else if (this == DeletionFailed) onDeletionFailed();
        else otherwise(Value);
    }
}
