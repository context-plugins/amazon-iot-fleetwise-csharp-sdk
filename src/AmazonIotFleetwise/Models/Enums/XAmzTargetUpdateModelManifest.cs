using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateModelManifest>))]
public sealed class XAmzTargetUpdateModelManifest : OpenStringEnum<XAmzTargetUpdateModelManifest>
{
    private XAmzTargetUpdateModelManifest(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateModelManifest IoTAutobahnControlPlaneUpdateModelManifest = new(
        "IoTAutobahnControlPlane.UpdateModelManifest");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneUpdateModelManifest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneUpdateModelManifest => onIoTAutobahnControlPlaneUpdateModelManifest(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneUpdateModelManifest, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneUpdateModelManifest) onIoTAutobahnControlPlaneUpdateModelManifest();
        else otherwise(Value);
    }
}
