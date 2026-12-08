using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// Determines whether to compress signals before transmitting data to Amazon Web Services IoT FleetWise. If you don't want to compress the signals, use OFF. If it's not specified, SNAPPY is used. Default: SNAPPY
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Compression>))]
public sealed class Compression : OpenStringEnum<Compression>
{
    private Compression(string value) : base(value)
    {
    }

    public static readonly Compression Off = new("OFF");

    public static readonly Compression Snappy = new("SNAPPY");

    public TResult Match<TResult>(Func<TResult> onOff, Func<TResult> onSnappy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == Snappy => onSnappy(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onSnappy, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == Snappy) onSnappy();
        else otherwise(Value);
    }
}
