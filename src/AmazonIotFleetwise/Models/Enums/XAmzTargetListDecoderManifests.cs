using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDecoderManifests>))]
public sealed class XAmzTargetListDecoderManifests : OpenStringEnum<XAmzTargetListDecoderManifests>
{
    private XAmzTargetListDecoderManifests(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDecoderManifests IoTAutobahnControlPlaneListDecoderManifests = new(
        "IoTAutobahnControlPlane.ListDecoderManifests");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneListDecoderManifests,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                IoTAutobahnControlPlaneListDecoderManifests => onIoTAutobahnControlPlaneListDecoderManifests(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneListDecoderManifests, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneListDecoderManifests) onIoTAutobahnControlPlaneListDecoderManifests();
        else otherwise(Value);
    }
}
