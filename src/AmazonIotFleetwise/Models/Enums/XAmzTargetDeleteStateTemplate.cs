using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteStateTemplate>))]
public sealed class XAmzTargetDeleteStateTemplate : OpenStringEnum<XAmzTargetDeleteStateTemplate>
{
    private XAmzTargetDeleteStateTemplate(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteStateTemplate IoTAutobahnControlPlaneDeleteStateTemplate = new(
        "IoTAutobahnControlPlane.DeleteStateTemplate");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneDeleteStateTemplate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneDeleteStateTemplate => onIoTAutobahnControlPlaneDeleteStateTemplate(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneDeleteStateTemplate, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneDeleteStateTemplate) onIoTAutobahnControlPlaneDeleteStateTemplate();
        else otherwise(Value);
    }
}
