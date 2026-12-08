using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The time increment type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UnitStorageMinimumTimeToLive>))]
public sealed class UnitStorageMinimumTimeToLive : OpenStringEnum<UnitStorageMinimumTimeToLive>
{
    private UnitStorageMinimumTimeToLive(string value) : base(value)
    {
    }

    public static readonly UnitStorageMinimumTimeToLive Hours = new("HOURS");

    public static readonly UnitStorageMinimumTimeToLive Days = new("DAYS");

    public static readonly UnitStorageMinimumTimeToLive Weeks = new("WEEKS");

    public TResult Match<TResult>(Func<TResult> onHours,
        Func<TResult> onDays,
        Func<TResult> onWeeks,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hours => onHours(),
            _ when this == Days => onDays(),
            _ when this == Weeks => onWeeks(),
            _ => otherwise(Value)
        };

    public void Match(Action onHours, Action onDays, Action onWeeks, Action<string> otherwise)
    {
        if (this == Hours) onHours();
        else if (this == Days) onDays();
        else if (this == Weeks) onWeeks();
        else otherwise(Value);
    }
}
