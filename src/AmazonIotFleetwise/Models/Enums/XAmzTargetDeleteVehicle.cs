using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteVehicle>))]
public sealed class XAmzTargetDeleteVehicle : OpenStringEnum<XAmzTargetDeleteVehicle>
{
    private XAmzTargetDeleteVehicle(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteVehicle IoTAutobahnControlPlaneDeleteVehicle = new(
        "IoTAutobahnControlPlane.DeleteVehicle");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneDeleteVehicle,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneDeleteVehicle => onIoTAutobahnControlPlaneDeleteVehicle(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneDeleteVehicle, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneDeleteVehicle) onIoTAutobahnControlPlaneDeleteVehicle();
        else otherwise(Value);
    }
}
