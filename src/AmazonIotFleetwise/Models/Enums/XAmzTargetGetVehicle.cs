using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetVehicle>))]
public sealed class XAmzTargetGetVehicle : OpenStringEnum<XAmzTargetGetVehicle>
{
    private XAmzTargetGetVehicle(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetVehicle IoTAutobahnControlPlaneGetVehicle = new(
        "IoTAutobahnControlPlane.GetVehicle");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneGetVehicle, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneGetVehicle => onIoTAutobahnControlPlaneGetVehicle(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneGetVehicle, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneGetVehicle) onIoTAutobahnControlPlaneGetVehicle();
        else otherwise(Value);
    }
}
