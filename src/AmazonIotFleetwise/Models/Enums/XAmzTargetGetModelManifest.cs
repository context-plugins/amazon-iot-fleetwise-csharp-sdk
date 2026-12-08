using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetModelManifest>))]
public sealed class XAmzTargetGetModelManifest : OpenStringEnum<XAmzTargetGetModelManifest>
{
    private XAmzTargetGetModelManifest(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetModelManifest IoTAutobahnControlPlaneGetModelManifest = new(
        "IoTAutobahnControlPlane.GetModelManifest");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneGetModelManifest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneGetModelManifest => onIoTAutobahnControlPlaneGetModelManifest(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneGetModelManifest, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneGetModelManifest) onIoTAutobahnControlPlaneGetModelManifest();
        else otherwise(Value);
    }
}
