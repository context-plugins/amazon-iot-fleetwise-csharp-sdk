using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// A unit of time.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Unit>))]
public sealed class Unit : OpenStringEnum<Unit>
{
    private Unit(string value) : base(value)
    {
    }

    public static readonly Unit Millisecond = new("MILLISECOND");

    public static readonly Unit Second = new("SECOND");

    public static readonly Unit Minute = new("MINUTE");

    public static readonly Unit Hour = new("HOUR");

    public TResult Match<TResult>(Func<TResult> onMillisecond,
        Func<TResult> onSecond,
        Func<TResult> onMinute,
        Func<TResult> onHour,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Millisecond => onMillisecond(),
            _ when this == Second => onSecond(),
            _ when this == Minute => onMinute(),
            _ when this == Hour => onHour(),
            _ => otherwise(Value)
        };

    public void Match(Action onMillisecond, Action onSecond, Action onMinute, Action onHour, Action<string> otherwise)
    {
        if (this == Millisecond) onMillisecond();
        else if (this == Second) onSecond();
        else if (this == Minute) onMinute();
        else if (this == Hour) onHour();
        else otherwise(Value);
    }
}
