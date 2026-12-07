using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The action the service insertion takes for traffic. send-via sends east-west traffic between attachments. send-to sends north-south traffic to the security appliance, and then from that to either the Internet or to an on-premesis location.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionServiceInsertionAction>))]
public sealed class ActionServiceInsertionAction : OpenStringEnum<ActionServiceInsertionAction>
{
    private ActionServiceInsertionAction(string value) : base(value)
    {
    }

    public static readonly ActionServiceInsertionAction SendVia = new("send-via");

    public static readonly ActionServiceInsertionAction SendTo = new("send-to");

    public TResult Match<TResult>(Func<TResult> onSendVia, Func<TResult> onSendTo, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SendVia => onSendVia(),
            _ when this == SendTo => onSendTo(),
            _ => otherwise(Value)
        };

    public void Match(Action onSendVia, Action onSendTo, Action<string> otherwise)
    {
        if (this == SendVia) onSendVia();
        else if (this == SendTo) onSendTo();
        else otherwise(Value);
    }
}
