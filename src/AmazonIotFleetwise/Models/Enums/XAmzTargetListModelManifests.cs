using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListModelManifests>))]
public sealed class XAmzTargetListModelManifests : OpenStringEnum<XAmzTargetListModelManifests>
{
    private XAmzTargetListModelManifests(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListModelManifests IoTAutobahnControlPlaneListModelManifests = new(
        "IoTAutobahnControlPlane.ListModelManifests");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneListModelManifests,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneListModelManifests => onIoTAutobahnControlPlaneListModelManifests(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneListModelManifests, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneListModelManifests) onIoTAutobahnControlPlaneListModelManifests();
        else otherwise(Value);
    }
}
