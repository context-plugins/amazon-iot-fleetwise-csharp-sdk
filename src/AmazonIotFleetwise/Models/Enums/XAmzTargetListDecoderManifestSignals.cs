using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDecoderManifestSignals>))]
public sealed class XAmzTargetListDecoderManifestSignals : OpenStringEnum<XAmzTargetListDecoderManifestSignals>
{
    private XAmzTargetListDecoderManifestSignals(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDecoderManifestSignals IoTAutobahnControlPlaneListDecoderManifestSignals = new(
        "IoTAutobahnControlPlane.ListDecoderManifestSignals");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneListDecoderManifestSignals,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                IoTAutobahnControlPlaneListDecoderManifestSignals => onIoTAutobahnControlPlaneListDecoderManifestSignals(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneListDecoderManifestSignals, Action<string> otherwise)
    {
        if (this ==
            IoTAutobahnControlPlaneListDecoderManifestSignals) onIoTAutobahnControlPlaneListDecoderManifestSignals();
        else otherwise(Value);
    }
}
