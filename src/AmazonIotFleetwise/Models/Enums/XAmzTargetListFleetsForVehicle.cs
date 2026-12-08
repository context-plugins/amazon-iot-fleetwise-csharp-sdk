using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListFleetsForVehicle>))]
public sealed class XAmzTargetListFleetsForVehicle : OpenStringEnum<XAmzTargetListFleetsForVehicle>
{
    private XAmzTargetListFleetsForVehicle(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListFleetsForVehicle IoTAutobahnControlPlaneListFleetsForVehicle = new(
        "IoTAutobahnControlPlane.ListFleetsForVehicle");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneListFleetsForVehicle,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                IoTAutobahnControlPlaneListFleetsForVehicle => onIoTAutobahnControlPlaneListFleetsForVehicle(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneListFleetsForVehicle, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneListFleetsForVehicle) onIoTAutobahnControlPlaneListFleetsForVehicle();
        else otherwise(Value);
    }
}
