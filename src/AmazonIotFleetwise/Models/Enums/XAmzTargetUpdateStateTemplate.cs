using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateStateTemplate>))]
public sealed class XAmzTargetUpdateStateTemplate : OpenStringEnum<XAmzTargetUpdateStateTemplate>
{
    private XAmzTargetUpdateStateTemplate(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateStateTemplate IoTAutobahnControlPlaneUpdateStateTemplate = new(
        "IoTAutobahnControlPlane.UpdateStateTemplate");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneUpdateStateTemplate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneUpdateStateTemplate => onIoTAutobahnControlPlaneUpdateStateTemplate(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneUpdateStateTemplate, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneUpdateStateTemplate) onIoTAutobahnControlPlaneUpdateStateTemplate();
        else otherwise(Value);
    }
}
