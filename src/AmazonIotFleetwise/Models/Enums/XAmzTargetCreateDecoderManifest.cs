using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateDecoderManifest>))]
public sealed class XAmzTargetCreateDecoderManifest : OpenStringEnum<XAmzTargetCreateDecoderManifest>
{
    private XAmzTargetCreateDecoderManifest(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateDecoderManifest IoTAutobahnControlPlaneCreateDecoderManifest = new(
        "IoTAutobahnControlPlane.CreateDecoderManifest");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneCreateDecoderManifest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                IoTAutobahnControlPlaneCreateDecoderManifest => onIoTAutobahnControlPlaneCreateDecoderManifest(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneCreateDecoderManifest, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneCreateDecoderManifest) onIoTAutobahnControlPlaneCreateDecoderManifest();
        else otherwise(Value);
    }
}
