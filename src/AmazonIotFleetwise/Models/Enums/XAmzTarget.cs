using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget IoTAutobahnControlPlaneBatchCreateVehicle = new(
        "IoTAutobahnControlPlane.BatchCreateVehicle");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneBatchCreateVehicle,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneBatchCreateVehicle => onIoTAutobahnControlPlaneBatchCreateVehicle(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneBatchCreateVehicle, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneBatchCreateVehicle) onIoTAutobahnControlPlaneBatchCreateVehicle();
        else otherwise(Value);
    }
}
