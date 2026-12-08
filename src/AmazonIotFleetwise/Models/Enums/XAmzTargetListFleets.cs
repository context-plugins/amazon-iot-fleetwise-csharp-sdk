using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListFleets>))]
public sealed class XAmzTargetListFleets : OpenStringEnum<XAmzTargetListFleets>
{
    private XAmzTargetListFleets(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListFleets IoTAutobahnControlPlaneListFleets = new(
        "IoTAutobahnControlPlane.ListFleets");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneListFleets, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneListFleets => onIoTAutobahnControlPlaneListFleets(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneListFleets, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneListFleets) onIoTAutobahnControlPlaneListFleets();
        else otherwise(Value);
    }
}
