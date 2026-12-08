using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateSignalCatalog>))]
public sealed class XAmzTargetCreateSignalCatalog : OpenStringEnum<XAmzTargetCreateSignalCatalog>
{
    private XAmzTargetCreateSignalCatalog(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateSignalCatalog IoTAutobahnControlPlaneCreateSignalCatalog = new(
        "IoTAutobahnControlPlane.CreateSignalCatalog");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneCreateSignalCatalog,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneCreateSignalCatalog => onIoTAutobahnControlPlaneCreateSignalCatalog(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneCreateSignalCatalog, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneCreateSignalCatalog) onIoTAutobahnControlPlaneCreateSignalCatalog();
        else otherwise(Value);
    }
}
