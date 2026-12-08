using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListSignalCatalogs>))]
public sealed class XAmzTargetListSignalCatalogs : OpenStringEnum<XAmzTargetListSignalCatalogs>
{
    private XAmzTargetListSignalCatalogs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListSignalCatalogs IoTAutobahnControlPlaneListSignalCatalogs = new(
        "IoTAutobahnControlPlane.ListSignalCatalogs");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneListSignalCatalogs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneListSignalCatalogs => onIoTAutobahnControlPlaneListSignalCatalogs(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneListSignalCatalogs, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneListSignalCatalogs) onIoTAutobahnControlPlaneListSignalCatalogs();
        else otherwise(Value);
    }
}
