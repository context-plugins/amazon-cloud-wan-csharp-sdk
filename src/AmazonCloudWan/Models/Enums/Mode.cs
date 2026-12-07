using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// Describes the mode packets take for the send-via action. This is not used when the action is send-to. dual-hop packets traverse attachments in both the source to the destination core network edges. This mode requires that an inspection attachment must be present in all Regions of the service insertion-enabled segments. For single-hop, packets traverse a single intermediate inserted attachment. You can use EdgeOverride to specify a specific edge to use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mode>))]
public sealed class Mode : OpenStringEnum<Mode>
{
    private Mode(string value) : base(value)
    {
    }

    public static readonly Mode DualHop = new("dual-hop");

    public static readonly Mode SingleHop = new("single-hop");

    public TResult Match<TResult>(Func<TResult> onDualHop,
        Func<TResult> onSingleHop,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DualHop => onDualHop(),
            _ when this == SingleHop => onSingleHop(),
            _ => otherwise(Value)
        };

    public void Match(Action onDualHop, Action onSingleHop, Action<string> otherwise)
    {
        if (this == DualHop) onDualHop();
        else if (this == SingleHop) onSingleHop();
        else otherwise(Value);
    }
}
