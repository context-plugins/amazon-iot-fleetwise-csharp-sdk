using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateVehicle>))]
public sealed class XAmzTargetCreateVehicle : OpenStringEnum<XAmzTargetCreateVehicle>
{
    private XAmzTargetCreateVehicle(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateVehicle IoTAutobahnControlPlaneCreateVehicle = new(
        "IoTAutobahnControlPlane.CreateVehicle");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneCreateVehicle,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneCreateVehicle => onIoTAutobahnControlPlaneCreateVehicle(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneCreateVehicle, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneCreateVehicle) onIoTAutobahnControlPlaneCreateVehicle();
        else otherwise(Value);
    }
}
