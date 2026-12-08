using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListVehicles>))]
public sealed class XAmzTargetListVehicles : OpenStringEnum<XAmzTargetListVehicles>
{
    private XAmzTargetListVehicles(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListVehicles IoTAutobahnControlPlaneListVehicles = new(
        "IoTAutobahnControlPlane.ListVehicles");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneListVehicles,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneListVehicles => onIoTAutobahnControlPlaneListVehicles(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneListVehicles, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneListVehicles) onIoTAutobahnControlPlaneListVehicles();
        else otherwise(Value);
    }
}
