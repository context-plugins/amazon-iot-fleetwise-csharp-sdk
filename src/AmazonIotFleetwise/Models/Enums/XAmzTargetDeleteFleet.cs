using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteFleet>))]
public sealed class XAmzTargetDeleteFleet : OpenStringEnum<XAmzTargetDeleteFleet>
{
    private XAmzTargetDeleteFleet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteFleet IoTAutobahnControlPlaneDeleteFleet = new(
        "IoTAutobahnControlPlane.DeleteFleet");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneDeleteFleet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneDeleteFleet => onIoTAutobahnControlPlaneDeleteFleet(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneDeleteFleet, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneDeleteFleet) onIoTAutobahnControlPlaneDeleteFleet();
        else otherwise(Value);
    }
}
