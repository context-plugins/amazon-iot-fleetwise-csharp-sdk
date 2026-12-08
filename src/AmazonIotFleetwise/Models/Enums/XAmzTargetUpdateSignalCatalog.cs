using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateSignalCatalog>))]
public sealed class XAmzTargetUpdateSignalCatalog : OpenStringEnum<XAmzTargetUpdateSignalCatalog>
{
    private XAmzTargetUpdateSignalCatalog(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateSignalCatalog IoTAutobahnControlPlaneUpdateSignalCatalog = new(
        "IoTAutobahnControlPlane.UpdateSignalCatalog");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneUpdateSignalCatalog,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneUpdateSignalCatalog => onIoTAutobahnControlPlaneUpdateSignalCatalog(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneUpdateSignalCatalog, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneUpdateSignalCatalog) onIoTAutobahnControlPlaneUpdateSignalCatalog();
        else otherwise(Value);
    }
}
