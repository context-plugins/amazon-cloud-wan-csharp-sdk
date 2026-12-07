using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The error code for the peering request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodePeeringError>))]
public sealed class CodePeeringError : OpenStringEnum<CodePeeringError>
{
    private CodePeeringError(string value) : base(value)
    {
    }

    public static readonly CodePeeringError TransitGatewayNotFound = new("TRANSIT_GATEWAY_NOT_FOUND");

    public static readonly CodePeeringError TransitGatewayPeersLimitExceeded = new(
        "TRANSIT_GATEWAY_PEERS_LIMIT_EXCEEDED");

    public static readonly CodePeeringError MissingPermissions = new("MISSING_PERMISSIONS");

    public static readonly CodePeeringError InternalError = new("INTERNAL_ERROR");

    public static readonly CodePeeringError EdgeLocationPeerDuplicate = new("EDGE_LOCATION_PEER_DUPLICATE");

    public static readonly CodePeeringError InvalidTransitGatewayState = new("INVALID_TRANSIT_GATEWAY_STATE");

    public static readonly CodePeeringError TransitGatewayEncryptionNotSupported = new(
        "TRANSIT_GATEWAY_ENCRYPTION_NOT_SUPPORTED");

    public static readonly CodePeeringError CreationFailed = new("CREATION_FAILED");

    public static readonly CodePeeringError DeletionFailed = new("DELETION_FAILED");

    public TResult Match<TResult>(Func<TResult> onTransitGatewayNotFound,
        Func<TResult> onTransitGatewayPeersLimitExceeded,
        Func<TResult> onMissingPermissions,
        Func<TResult> onInternalError,
        Func<TResult> onEdgeLocationPeerDuplicate,
        Func<TResult> onInvalidTransitGatewayState,
        Func<TResult> onTransitGatewayEncryptionNotSupported,
        Func<TResult> onCreationFailed,
        Func<TResult> onDeletionFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TransitGatewayNotFound => onTransitGatewayNotFound(),
            _ when this == TransitGatewayPeersLimitExceeded => onTransitGatewayPeersLimitExceeded(),
            _ when this == MissingPermissions => onMissingPermissions(),
            _ when this == InternalError => onInternalError(),
            _ when this == EdgeLocationPeerDuplicate => onEdgeLocationPeerDuplicate(),
            _ when this == InvalidTransitGatewayState => onInvalidTransitGatewayState(),
            _ when this == TransitGatewayEncryptionNotSupported => onTransitGatewayEncryptionNotSupported(),
            _ when this == CreationFailed => onCreationFailed(),
            _ when this == DeletionFailed => onDeletionFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onTransitGatewayNotFound,
        Action onTransitGatewayPeersLimitExceeded,
        Action onMissingPermissions,
        Action onInternalError,
        Action onEdgeLocationPeerDuplicate,
        Action onInvalidTransitGatewayState,
        Action onTransitGatewayEncryptionNotSupported,
        Action onCreationFailed,
        Action onDeletionFailed,
        Action<string> otherwise)
    {
        if (this == TransitGatewayNotFound) onTransitGatewayNotFound();
        else if (this == TransitGatewayPeersLimitExceeded) onTransitGatewayPeersLimitExceeded();
        else if (this == MissingPermissions) onMissingPermissions();
        else if (this == InternalError) onInternalError();
        else if (this == EdgeLocationPeerDuplicate) onEdgeLocationPeerDuplicate();
        else if (this == InvalidTransitGatewayState) onInvalidTransitGatewayState();
        else if (this == TransitGatewayEncryptionNotSupported) onTransitGatewayEncryptionNotSupported();
        else if (this == CreationFailed) onCreationFailed();
        else if (this == DeletionFailed) onDeletionFailed();
        else otherwise(Value);
    }
}
