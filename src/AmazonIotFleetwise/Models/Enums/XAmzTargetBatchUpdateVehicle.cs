using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchUpdateVehicle>))]
public sealed class XAmzTargetBatchUpdateVehicle : OpenStringEnum<XAmzTargetBatchUpdateVehicle>
{
    private XAmzTargetBatchUpdateVehicle(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchUpdateVehicle IoTAutobahnControlPlaneBatchUpdateVehicle = new(
        "IoTAutobahnControlPlane.BatchUpdateVehicle");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneBatchUpdateVehicle,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneBatchUpdateVehicle => onIoTAutobahnControlPlaneBatchUpdateVehicle(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneBatchUpdateVehicle, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneBatchUpdateVehicle) onIoTAutobahnControlPlaneBatchUpdateVehicle();
        else otherwise(Value);
    }
}
