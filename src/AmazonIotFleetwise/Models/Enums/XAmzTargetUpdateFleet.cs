using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateFleet>))]
public sealed class XAmzTargetUpdateFleet : OpenStringEnum<XAmzTargetUpdateFleet>
{
    private XAmzTargetUpdateFleet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateFleet IoTAutobahnControlPlaneUpdateFleet = new(
        "IoTAutobahnControlPlane.UpdateFleet");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneUpdateFleet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneUpdateFleet => onIoTAutobahnControlPlaneUpdateFleet(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneUpdateFleet, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneUpdateFleet) onIoTAutobahnControlPlaneUpdateFleet();
        else otherwise(Value);
    }
}
