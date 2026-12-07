using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The current state of a core network.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAwsNetworkManagerCoreNetworksApi>))]
public sealed class StateAwsNetworkManagerCoreNetworksApi : OpenStringEnum<StateAwsNetworkManagerCoreNetworksApi>
{
    private StateAwsNetworkManagerCoreNetworksApi(string value) : base(value)
    {
    }

    public static readonly StateAwsNetworkManagerCoreNetworksApi Creating = new("CREATING");

    public static readonly StateAwsNetworkManagerCoreNetworksApi Updating = new("UPDATING");

    public static readonly StateAwsNetworkManagerCoreNetworksApi Available = new("AVAILABLE");

    public static readonly StateAwsNetworkManagerCoreNetworksApi Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onUpdating,
        Action onAvailable,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
