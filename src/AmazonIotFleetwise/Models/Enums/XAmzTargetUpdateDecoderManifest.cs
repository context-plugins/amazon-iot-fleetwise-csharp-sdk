using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateDecoderManifest>))]
public sealed class XAmzTargetUpdateDecoderManifest : OpenStringEnum<XAmzTargetUpdateDecoderManifest>
{
    private XAmzTargetUpdateDecoderManifest(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateDecoderManifest IoTAutobahnControlPlaneUpdateDecoderManifest = new(
        "IoTAutobahnControlPlane.UpdateDecoderManifest");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneUpdateDecoderManifest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                IoTAutobahnControlPlaneUpdateDecoderManifest => onIoTAutobahnControlPlaneUpdateDecoderManifest(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneUpdateDecoderManifest, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneUpdateDecoderManifest) onIoTAutobahnControlPlaneUpdateDecoderManifest();
        else otherwise(Value);
    }
}
