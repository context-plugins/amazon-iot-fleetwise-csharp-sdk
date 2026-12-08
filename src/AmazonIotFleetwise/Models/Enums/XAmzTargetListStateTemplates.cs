using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListStateTemplates>))]
public sealed class XAmzTargetListStateTemplates : OpenStringEnum<XAmzTargetListStateTemplates>
{
    private XAmzTargetListStateTemplates(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListStateTemplates IoTAutobahnControlPlaneListStateTemplates = new(
        "IoTAutobahnControlPlane.ListStateTemplates");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneListStateTemplates,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneListStateTemplates => onIoTAutobahnControlPlaneListStateTemplates(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneListStateTemplates, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneListStateTemplates) onIoTAutobahnControlPlaneListStateTemplates();
        else otherwise(Value);
    }
}
