using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// Indicates the mode in which the signal fetch is triggered.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TriggerModeConditionBasedSignalFetchConfig>))]
public sealed class TriggerModeConditionBasedSignalFetchConfig : OpenStringEnum<TriggerModeConditionBasedSignalFetchConfig>
{
    private TriggerModeConditionBasedSignalFetchConfig(string value) : base(value)
    {
    }

    public static readonly TriggerModeConditionBasedSignalFetchConfig Always = new("ALWAYS");

    public static readonly TriggerModeConditionBasedSignalFetchConfig RisingEdge = new("RISING_EDGE");

    public TResult Match<TResult>(Func<TResult> onAlways,
        Func<TResult> onRisingEdge,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Always => onAlways(),
            _ when this == RisingEdge => onRisingEdge(),
            _ => otherwise(Value)
        };

    public void Match(Action onAlways, Action onRisingEdge, Action<string> otherwise)
    {
        if (this == Always) onAlways();
        else if (this == RisingEdge) onRisingEdge();
        else otherwise(Value);
    }
}
