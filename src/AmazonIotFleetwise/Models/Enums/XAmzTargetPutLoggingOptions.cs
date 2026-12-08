using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutLoggingOptions>))]
public sealed class XAmzTargetPutLoggingOptions : OpenStringEnum<XAmzTargetPutLoggingOptions>
{
    private XAmzTargetPutLoggingOptions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutLoggingOptions IoTAutobahnControlPlanePutLoggingOptions = new(
        "IoTAutobahnControlPlane.PutLoggingOptions");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlanePutLoggingOptions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlanePutLoggingOptions => onIoTAutobahnControlPlanePutLoggingOptions(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlanePutLoggingOptions, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlanePutLoggingOptions) onIoTAutobahnControlPlanePutLoggingOptions();
        else otherwise(Value);
    }
}
