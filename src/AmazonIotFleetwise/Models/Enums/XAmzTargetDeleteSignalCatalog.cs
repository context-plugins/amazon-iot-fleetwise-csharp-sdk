using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteSignalCatalog>))]
public sealed class XAmzTargetDeleteSignalCatalog : OpenStringEnum<XAmzTargetDeleteSignalCatalog>
{
    private XAmzTargetDeleteSignalCatalog(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteSignalCatalog IoTAutobahnControlPlaneDeleteSignalCatalog = new(
        "IoTAutobahnControlPlane.DeleteSignalCatalog");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneDeleteSignalCatalog,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneDeleteSignalCatalog => onIoTAutobahnControlPlaneDeleteSignalCatalog(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneDeleteSignalCatalog, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneDeleteSignalCatalog) onIoTAutobahnControlPlaneDeleteSignalCatalog();
        else otherwise(Value);
    }
}
