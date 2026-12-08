using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetFleet>))]
public sealed class XAmzTargetGetFleet : OpenStringEnum<XAmzTargetGetFleet>
{
    private XAmzTargetGetFleet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetFleet IoTAutobahnControlPlaneGetFleet = new("IoTAutobahnControlPlane.GetFleet");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneGetFleet, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneGetFleet => onIoTAutobahnControlPlaneGetFleet(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneGetFleet, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneGetFleet) onIoTAutobahnControlPlaneGetFleet();
        else otherwise(Value);
    }
}
