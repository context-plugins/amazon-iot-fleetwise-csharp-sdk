using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisassociateVehicleFleet>))]
public sealed class XAmzTargetDisassociateVehicleFleet : OpenStringEnum<XAmzTargetDisassociateVehicleFleet>
{
    private XAmzTargetDisassociateVehicleFleet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisassociateVehicleFleet IoTAutobahnControlPlaneDisassociateVehicleFleet = new(
        "IoTAutobahnControlPlane.DisassociateVehicleFleet");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneDisassociateVehicleFleet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                IoTAutobahnControlPlaneDisassociateVehicleFleet => onIoTAutobahnControlPlaneDisassociateVehicleFleet(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneDisassociateVehicleFleet, Action<string> otherwise)
    {
        if (this ==
            IoTAutobahnControlPlaneDisassociateVehicleFleet) onIoTAutobahnControlPlaneDisassociateVehicleFleet();
        else otherwise(Value);
    }
}
