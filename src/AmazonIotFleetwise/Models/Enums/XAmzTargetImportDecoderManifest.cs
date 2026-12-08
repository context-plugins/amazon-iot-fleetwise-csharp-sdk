using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetImportDecoderManifest>))]
public sealed class XAmzTargetImportDecoderManifest : OpenStringEnum<XAmzTargetImportDecoderManifest>
{
    private XAmzTargetImportDecoderManifest(string value) : base(value)
    {
    }

    public static readonly XAmzTargetImportDecoderManifest IoTAutobahnControlPlaneImportDecoderManifest = new(
        "IoTAutobahnControlPlane.ImportDecoderManifest");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneImportDecoderManifest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                IoTAutobahnControlPlaneImportDecoderManifest => onIoTAutobahnControlPlaneImportDecoderManifest(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneImportDecoderManifest, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneImportDecoderManifest) onIoTAutobahnControlPlaneImportDecoderManifest();
        else otherwise(Value);
    }
}
