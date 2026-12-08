using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListSignalCatalogNodes>))]
public sealed class XAmzTargetListSignalCatalogNodes : OpenStringEnum<XAmzTargetListSignalCatalogNodes>
{
    private XAmzTargetListSignalCatalogNodes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListSignalCatalogNodes IoTAutobahnControlPlaneListSignalCatalogNodes = new(
        "IoTAutobahnControlPlane.ListSignalCatalogNodes");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneListSignalCatalogNodes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                IoTAutobahnControlPlaneListSignalCatalogNodes => onIoTAutobahnControlPlaneListSignalCatalogNodes(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneListSignalCatalogNodes, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneListSignalCatalogNodes) onIoTAutobahnControlPlaneListSignalCatalogNodes();
        else otherwise(Value);
    }
}
