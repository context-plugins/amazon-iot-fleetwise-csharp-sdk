using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteDecoderManifest>))]
public sealed class XAmzTargetDeleteDecoderManifest : OpenStringEnum<XAmzTargetDeleteDecoderManifest>
{
    private XAmzTargetDeleteDecoderManifest(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteDecoderManifest IoTAutobahnControlPlaneDeleteDecoderManifest = new(
        "IoTAutobahnControlPlane.DeleteDecoderManifest");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneDeleteDecoderManifest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                IoTAutobahnControlPlaneDeleteDecoderManifest => onIoTAutobahnControlPlaneDeleteDecoderManifest(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneDeleteDecoderManifest, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneDeleteDecoderManifest) onIoTAutobahnControlPlaneDeleteDecoderManifest();
        else otherwise(Value);
    }
}
