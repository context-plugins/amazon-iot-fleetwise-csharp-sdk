using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetLoggingOptions>))]
public sealed class XAmzTargetGetLoggingOptions : OpenStringEnum<XAmzTargetGetLoggingOptions>
{
    private XAmzTargetGetLoggingOptions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetLoggingOptions IoTAutobahnControlPlaneGetLoggingOptions = new(
        "IoTAutobahnControlPlane.GetLoggingOptions");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneGetLoggingOptions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneGetLoggingOptions => onIoTAutobahnControlPlaneGetLoggingOptions(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneGetLoggingOptions, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneGetLoggingOptions) onIoTAutobahnControlPlaneGetLoggingOptions();
        else otherwise(Value);
    }
}
