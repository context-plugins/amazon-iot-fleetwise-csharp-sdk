using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource IoTAutobahnControlPlaneUntagResource = new(
        "IoTAutobahnControlPlane.UntagResource");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneUntagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneUntagResource => onIoTAutobahnControlPlaneUntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneUntagResource, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneUntagResource) onIoTAutobahnControlPlaneUntagResource();
        else otherwise(Value);
    }
}
