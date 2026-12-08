using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The value type of the signal. The default value is INTEGER.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SignalValueType>))]
public sealed class SignalValueType : OpenStringEnum<SignalValueType>
{
    private SignalValueType(string value) : base(value)
    {
    }

    public static readonly SignalValueType Integer = new("INTEGER");

    public static readonly SignalValueType FloatingPoint = new("FLOATING_POINT");

    public TResult Match<TResult>(Func<TResult> onInteger,
        Func<TResult> onFloatingPoint,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Integer => onInteger(),
            _ when this == FloatingPoint => onFloatingPoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onInteger, Action onFloatingPoint, Action<string> otherwise)
    {
        if (this == Integer) onInteger();
        else if (this == FloatingPoint) onFloatingPoint();
        else otherwise(Value);
    }
}
