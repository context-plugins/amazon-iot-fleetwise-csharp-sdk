using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateFleet>))]
public sealed class XAmzTargetCreateFleet : OpenStringEnum<XAmzTargetCreateFleet>
{
    private XAmzTargetCreateFleet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateFleet IoTAutobahnControlPlaneCreateFleet = new(
        "IoTAutobahnControlPlane.CreateFleet");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneCreateFleet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneCreateFleet => onIoTAutobahnControlPlaneCreateFleet(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneCreateFleet, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneCreateFleet) onIoTAutobahnControlPlaneCreateFleet();
        else otherwise(Value);
    }
}
