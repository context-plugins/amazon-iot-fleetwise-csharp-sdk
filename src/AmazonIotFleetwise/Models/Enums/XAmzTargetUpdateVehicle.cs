using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateVehicle>))]
public sealed class XAmzTargetUpdateVehicle : OpenStringEnum<XAmzTargetUpdateVehicle>
{
    private XAmzTargetUpdateVehicle(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateVehicle IoTAutobahnControlPlaneUpdateVehicle = new(
        "IoTAutobahnControlPlane.UpdateVehicle");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneUpdateVehicle,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneUpdateVehicle => onIoTAutobahnControlPlaneUpdateVehicle(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneUpdateVehicle, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneUpdateVehicle) onIoTAutobahnControlPlaneUpdateVehicle();
        else otherwise(Value);
    }
}
