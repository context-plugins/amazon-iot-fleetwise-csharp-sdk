using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDecoderManifest>))]
public sealed class XAmzTargetGetDecoderManifest : OpenStringEnum<XAmzTargetGetDecoderManifest>
{
    private XAmzTargetGetDecoderManifest(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDecoderManifest IoTAutobahnControlPlaneGetDecoderManifest = new(
        "IoTAutobahnControlPlane.GetDecoderManifest");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneGetDecoderManifest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneGetDecoderManifest => onIoTAutobahnControlPlaneGetDecoderManifest(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneGetDecoderManifest, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneGetDecoderManifest) onIoTAutobahnControlPlaneGetDecoderManifest();
        else otherwise(Value);
    }
}
