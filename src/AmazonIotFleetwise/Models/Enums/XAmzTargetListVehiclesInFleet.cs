using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListVehiclesInFleet>))]
public sealed class XAmzTargetListVehiclesInFleet : OpenStringEnum<XAmzTargetListVehiclesInFleet>
{
    private XAmzTargetListVehiclesInFleet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListVehiclesInFleet IoTAutobahnControlPlaneListVehiclesInFleet = new(
        "IoTAutobahnControlPlane.ListVehiclesInFleet");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneListVehiclesInFleet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneListVehiclesInFleet => onIoTAutobahnControlPlaneListVehiclesInFleet(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneListVehiclesInFleet, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneListVehiclesInFleet) onIoTAutobahnControlPlaneListVehiclesInFleet();
        else otherwise(Value);
    }
}
