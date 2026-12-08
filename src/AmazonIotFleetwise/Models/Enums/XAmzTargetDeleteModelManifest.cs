using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteModelManifest>))]
public sealed class XAmzTargetDeleteModelManifest : OpenStringEnum<XAmzTargetDeleteModelManifest>
{
    private XAmzTargetDeleteModelManifest(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteModelManifest IoTAutobahnControlPlaneDeleteModelManifest = new(
        "IoTAutobahnControlPlane.DeleteModelManifest");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneDeleteModelManifest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneDeleteModelManifest => onIoTAutobahnControlPlaneDeleteModelManifest(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneDeleteModelManifest, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneDeleteModelManifest) onIoTAutobahnControlPlaneDeleteModelManifest();
        else otherwise(Value);
    }
}
