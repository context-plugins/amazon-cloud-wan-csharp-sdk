using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The state of the global network.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAwsNetworkManagerGlobalNetworksApi>))]
public sealed class StateAwsNetworkManagerGlobalNetworksApi : OpenStringEnum<StateAwsNetworkManagerGlobalNetworksApi>
{
    private StateAwsNetworkManagerGlobalNetworksApi(string value) : base(value)
    {
    }

    public static readonly StateAwsNetworkManagerGlobalNetworksApi Pending = new("PENDING");

    public static readonly StateAwsNetworkManagerGlobalNetworksApi Available = new("AVAILABLE");

    public static readonly StateAwsNetworkManagerGlobalNetworksApi Deleting = new("DELETING");

    public static readonly StateAwsNetworkManagerGlobalNetworksApi Updating = new("UPDATING");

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
