using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The action to take for a core network.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionEnum>))]
public sealed class ActionEnum : OpenStringEnum<ActionEnum>
{
    private ActionEnum(string value) : base(value)
    {
    }

    public static readonly ActionEnum Add = new("ADD");

    public static readonly ActionEnum Modify = new("MODIFY");

    public static readonly ActionEnum Remove = new("REMOVE");

    public TResult Match<TResult>(Func<TResult> onAdd,
        Func<TResult> onModify,
        Func<TResult> onRemove,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Add => onAdd(),
            _ when this == Modify => onModify(),
            _ when this == Remove => onRemove(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdd, Action onModify, Action onRemove, Action<string> otherwise)
    {
        if (this == Add) onAdd();
        else if (this == Modify) onModify();
        else if (this == Remove) onRemove();
        else otherwise(Value);
    }
}
