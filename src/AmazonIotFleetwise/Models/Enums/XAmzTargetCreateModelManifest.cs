using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateModelManifest>))]
public sealed class XAmzTargetCreateModelManifest : OpenStringEnum<XAmzTargetCreateModelManifest>
{
    private XAmzTargetCreateModelManifest(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateModelManifest IoTAutobahnControlPlaneCreateModelManifest = new(
        "IoTAutobahnControlPlane.CreateModelManifest");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneCreateModelManifest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneCreateModelManifest => onIoTAutobahnControlPlaneCreateModelManifest(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneCreateModelManifest, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneCreateModelManifest) onIoTAutobahnControlPlaneCreateModelManifest();
        else otherwise(Value);
    }
}
