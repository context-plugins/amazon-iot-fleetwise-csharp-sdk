using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAssociateVehicleFleet>))]
public sealed class XAmzTargetAssociateVehicleFleet : OpenStringEnum<XAmzTargetAssociateVehicleFleet>
{
    private XAmzTargetAssociateVehicleFleet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAssociateVehicleFleet IoTAutobahnControlPlaneAssociateVehicleFleet = new(
        "IoTAutobahnControlPlane.AssociateVehicleFleet");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneAssociateVehicleFleet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                IoTAutobahnControlPlaneAssociateVehicleFleet => onIoTAutobahnControlPlaneAssociateVehicleFleet(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneAssociateVehicleFleet, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneAssociateVehicleFleet) onIoTAutobahnControlPlaneAssociateVehicleFleet();
        else otherwise(Value);
    }
}
