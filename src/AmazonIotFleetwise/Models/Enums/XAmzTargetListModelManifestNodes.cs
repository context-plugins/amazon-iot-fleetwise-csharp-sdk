using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListModelManifestNodes>))]
public sealed class XAmzTargetListModelManifestNodes : OpenStringEnum<XAmzTargetListModelManifestNodes>
{
    private XAmzTargetListModelManifestNodes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListModelManifestNodes IoTAutobahnControlPlaneListModelManifestNodes = new(
        "IoTAutobahnControlPlane.ListModelManifestNodes");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneListModelManifestNodes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                IoTAutobahnControlPlaneListModelManifestNodes => onIoTAutobahnControlPlaneListModelManifestNodes(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneListModelManifestNodes, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneListModelManifestNodes) onIoTAutobahnControlPlaneListModelManifestNodes();
        else otherwise(Value);
    }
}
