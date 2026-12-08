using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource IoTAutobahnControlPlaneTagResource = new(
        "IoTAutobahnControlPlane.TagResource");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneTagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneTagResource => onIoTAutobahnControlPlaneTagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneTagResource, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneTagResource) onIoTAutobahnControlPlaneTagResource();
        else otherwise(Value);
    }
}
