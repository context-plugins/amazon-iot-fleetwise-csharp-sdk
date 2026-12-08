using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetStateTemplate>))]
public sealed class XAmzTargetGetStateTemplate : OpenStringEnum<XAmzTargetGetStateTemplate>
{
    private XAmzTargetGetStateTemplate(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetStateTemplate IoTAutobahnControlPlaneGetStateTemplate = new(
        "IoTAutobahnControlPlane.GetStateTemplate");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneGetStateTemplate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneGetStateTemplate => onIoTAutobahnControlPlaneGetStateTemplate(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneGetStateTemplate, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneGetStateTemplate) onIoTAutobahnControlPlaneGetStateTemplate();
        else otherwise(Value);
    }
}
