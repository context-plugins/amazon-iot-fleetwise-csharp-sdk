using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetVehicleStatus>))]
public sealed class XAmzTargetGetVehicleStatus : OpenStringEnum<XAmzTargetGetVehicleStatus>
{
    private XAmzTargetGetVehicleStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetVehicleStatus IoTAutobahnControlPlaneGetVehicleStatus = new(
        "IoTAutobahnControlPlane.GetVehicleStatus");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneGetVehicleStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneGetVehicleStatus => onIoTAutobahnControlPlaneGetVehicleStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneGetVehicleStatus, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneGetVehicleStatus) onIoTAutobahnControlPlaneGetVehicleStatus();
        else otherwise(Value);
    }
}
