using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource IoTAutobahnControlPlaneListTagsForResource = new(
        "IoTAutobahnControlPlane.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneListTagsForResource => onIoTAutobahnControlPlaneListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneListTagsForResource, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneListTagsForResource) onIoTAutobahnControlPlaneListTagsForResource();
        else otherwise(Value);
    }
}
