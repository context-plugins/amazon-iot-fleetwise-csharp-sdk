using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetSignalCatalog>))]
public sealed class XAmzTargetGetSignalCatalog : OpenStringEnum<XAmzTargetGetSignalCatalog>
{
    private XAmzTargetGetSignalCatalog(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetSignalCatalog IoTAutobahnControlPlaneGetSignalCatalog = new(
        "IoTAutobahnControlPlane.GetSignalCatalog");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneGetSignalCatalog,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneGetSignalCatalog => onIoTAutobahnControlPlaneGetSignalCatalog(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneGetSignalCatalog, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneGetSignalCatalog) onIoTAutobahnControlPlaneGetSignalCatalog();
        else otherwise(Value);
    }
}
