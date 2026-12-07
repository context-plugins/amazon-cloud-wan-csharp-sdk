using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The reason for the error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Reason>))]
public sealed class Reason : OpenStringEnum<Reason>
{
    private Reason(string value) : base(value)
    {
    }

    public static readonly Reason UnknownOperation = new("UnknownOperation");

    public static readonly Reason CannotParse = new("CannotParse");

    public static readonly Reason FieldValidationFailed = new("FieldValidationFailed");

    public static readonly Reason Other = new("Other");

    public TResult Match<TResult>(Func<TResult> onUnknownOperation,
        Func<TResult> onCannotParse,
        Func<TResult> onFieldValidationFailed,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UnknownOperation => onUnknownOperation(),
            _ when this == CannotParse => onCannotParse(),
            _ when this == FieldValidationFailed => onFieldValidationFailed(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknownOperation,
        Action onCannotParse,
        Action onFieldValidationFailed,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == UnknownOperation) onUnknownOperation();
        else if (this == CannotParse) onCannotParse();
        else if (this == FieldValidationFailed) onFieldValidationFailed();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
