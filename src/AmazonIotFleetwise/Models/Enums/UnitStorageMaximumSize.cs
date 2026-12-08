using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The data type of the data to store.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UnitStorageMaximumSize>))]
public sealed class UnitStorageMaximumSize : OpenStringEnum<UnitStorageMaximumSize>
{
    private UnitStorageMaximumSize(string value) : base(value)
    {
    }

    public static readonly UnitStorageMaximumSize Mb = new("MB");

    public static readonly UnitStorageMaximumSize Gb = new("GB");

    public static readonly UnitStorageMaximumSize Tb = new("TB");

    public TResult Match<TResult>(Func<TResult> onMb,
        Func<TResult> onGb,
        Func<TResult> onTb,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Mb => onMb(),
            _ when this == Gb => onGb(),
            _ when this == Tb => onTb(),
            _ => otherwise(Value)
        };

    public void Match(Action onMb, Action onGb, Action onTb, Action<string> otherwise)
    {
        if (this == Mb) onMb();
        else if (this == Gb) onGb();
        else if (this == Tb) onTb();
        else otherwise(Value);
    }
}
