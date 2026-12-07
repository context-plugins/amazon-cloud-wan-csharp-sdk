using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The code for the state reason.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAwsNetworkManagerTransitGatewayRegistrationsApi>))]
public sealed class CodeAwsNetworkManagerTransitGatewayRegistrationsApi : OpenStringEnum<CodeAwsNetworkManagerTransitGatewayRegistrationsApi>
{
    private CodeAwsNetworkManagerTransitGatewayRegistrationsApi(string value) : base(value)
    {
    }

    public static readonly CodeAwsNetworkManagerTransitGatewayRegistrationsApi Pending = new("PENDING");

    public static readonly CodeAwsNetworkManagerTransitGatewayRegistrationsApi Available = new("AVAILABLE");

    public static readonly CodeAwsNetworkManagerTransitGatewayRegistrationsApi Deleting = new("DELETING");

    public static readonly CodeAwsNetworkManagerTransitGatewayRegistrationsApi Deleted = new("DELETED");

    public static readonly CodeAwsNetworkManagerTransitGatewayRegistrationsApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onAvailable,
        Action onDeleting,
        Action onDeleted,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
