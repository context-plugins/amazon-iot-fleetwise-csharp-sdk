using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDecoderManifestNetworkInterfaces>))]
public sealed class XAmzTargetListDecoderManifestNetworkInterfaces : OpenStringEnum<XAmzTargetListDecoderManifestNetworkInterfaces>
{
    private XAmzTargetListDecoderManifestNetworkInterfaces(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDecoderManifestNetworkInterfaces IoTAutobahnControlPlaneListDecoderManifestNetworkInterfaces = new(
        "IoTAutobahnControlPlane.ListDecoderManifestNetworkInterfaces");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneListDecoderManifestNetworkInterfaces,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                IoTAutobahnControlPlaneListDecoderManifestNetworkInterfaces => onIoTAutobahnControlPlaneListDecoderManifestNetworkInterfaces(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneListDecoderManifestNetworkInterfaces, Action<string> otherwise)
    {
        if (this ==
            IoTAutobahnControlPlaneListDecoderManifestNetworkInterfaces) onIoTAutobahnControlPlaneListDecoderManifestNetworkInterfaces();
        else otherwise(Value);
    }
}
