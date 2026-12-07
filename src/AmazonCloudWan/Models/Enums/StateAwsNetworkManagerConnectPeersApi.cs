using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The state of the Connect peer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAwsNetworkManagerConnectPeersApi>))]
public sealed class StateAwsNetworkManagerConnectPeersApi : OpenStringEnum<StateAwsNetworkManagerConnectPeersApi>
{
    private StateAwsNetworkManagerConnectPeersApi(string value) : base(value)
    {
    }

    public static readonly StateAwsNetworkManagerConnectPeersApi Creating = new("CREATING");

    public static readonly StateAwsNetworkManagerConnectPeersApi Failed = new("FAILED");

    public static readonly StateAwsNetworkManagerConnectPeersApi Available = new("AVAILABLE");

    public static readonly StateAwsNetworkManagerConnectPeersApi Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onFailed,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Failed => onFailed(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onFailed,
        Action onAvailable,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Failed) onFailed();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
