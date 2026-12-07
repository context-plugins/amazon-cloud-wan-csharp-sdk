using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The state of the site.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAwsNetworkManagerSitesApi>))]
public sealed class StateAwsNetworkManagerSitesApi : OpenStringEnum<StateAwsNetworkManagerSitesApi>
{
    private StateAwsNetworkManagerSitesApi(string value) : base(value)
    {
    }

    public static readonly StateAwsNetworkManagerSitesApi Pending = new("PENDING");

    public static readonly StateAwsNetworkManagerSitesApi Available = new("AVAILABLE");

    public static readonly StateAwsNetworkManagerSitesApi Deleting = new("DELETING");

    public static readonly StateAwsNetworkManagerSitesApi Updating = new("UPDATING");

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
