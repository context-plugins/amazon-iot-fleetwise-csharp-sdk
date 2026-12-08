using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The reason the input failed to satisfy the constraints specified by an Amazon Web Services service.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonUnknownOperation>))]
public sealed class ReasonUnknownOperation : OpenStringEnum<ReasonUnknownOperation>
{
    private ReasonUnknownOperation(string value) : base(value)
    {
    }

    public static readonly ReasonUnknownOperation UnknownOperation = new("unknownOperation");

    public static readonly ReasonUnknownOperation CannotParse = new("cannotParse");

    public static readonly ReasonUnknownOperation FieldValidationFailed = new("fieldValidationFailed");

    public static readonly ReasonUnknownOperation Other = new("other");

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
