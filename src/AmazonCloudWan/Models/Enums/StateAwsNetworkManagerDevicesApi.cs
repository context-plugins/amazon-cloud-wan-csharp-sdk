using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The device state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAwsNetworkManagerDevicesApi>))]
public sealed class StateAwsNetworkManagerDevicesApi : OpenStringEnum<StateAwsNetworkManagerDevicesApi>
{
    private StateAwsNetworkManagerDevicesApi(string value) : base(value)
    {
    }

    public static readonly StateAwsNetworkManagerDevicesApi Pending = new("PENDING");

    public static readonly StateAwsNetworkManagerDevicesApi Available = new("AVAILABLE");

    public static readonly StateAwsNetworkManagerDevicesApi Deleting = new("DELETING");

    public static readonly StateAwsNetworkManagerDevicesApi Updating = new("UPDATING");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<TResult> onUpdating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ when this == Updating => onUpdating(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onAvailable,
        Action onDeleting,
        Action onUpdating,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else if (this == Updating) onUpdating();
        else otherwise(Value);
    }
}
