using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetImportSignalCatalog>))]
public sealed class XAmzTargetImportSignalCatalog : OpenStringEnum<XAmzTargetImportSignalCatalog>
{
    private XAmzTargetImportSignalCatalog(string value) : base(value)
    {
    }

    public static readonly XAmzTargetImportSignalCatalog IoTAutobahnControlPlaneImportSignalCatalog = new(
        "IoTAutobahnControlPlane.ImportSignalCatalog");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneImportSignalCatalog,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneImportSignalCatalog => onIoTAutobahnControlPlaneImportSignalCatalog(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneImportSignalCatalog, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneImportSignalCatalog) onIoTAutobahnControlPlaneImportSignalCatalog();
        else otherwise(Value);
    }
}
