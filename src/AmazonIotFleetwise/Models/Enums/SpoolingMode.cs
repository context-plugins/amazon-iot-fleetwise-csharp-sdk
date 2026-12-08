using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// Determines whether to store collected data after a vehicle lost a connection with the cloud. After a connection is re-established, the data is automatically forwarded to Amazon Web Services IoT FleetWise. If you want to store collected data when a vehicle loses connection with the cloud, use TO_DISK. If it's not specified, OFF is used. Default: OFF
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpoolingMode>))]
public sealed class SpoolingMode : OpenStringEnum<SpoolingMode>
{
    private SpoolingMode(string value) : base(value)
    {
    }

    public static readonly SpoolingMode Off = new("OFF");

    public static readonly SpoolingMode ToDisk = new("TO_DISK");

    public TResult Match<TResult>(Func<TResult> onOff, Func<TResult> onToDisk, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == ToDisk => onToDisk(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onToDisk, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == ToDisk) onToDisk();
        else otherwise(Value);
    }
}
