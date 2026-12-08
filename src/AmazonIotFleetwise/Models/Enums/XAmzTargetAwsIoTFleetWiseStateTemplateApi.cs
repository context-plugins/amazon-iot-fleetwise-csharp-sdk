using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsIoTFleetWiseStateTemplateApi>))]
public sealed class XAmzTargetAwsIoTFleetWiseStateTemplateApi : OpenStringEnum<XAmzTargetAwsIoTFleetWiseStateTemplateApi>
{
    private XAmzTargetAwsIoTFleetWiseStateTemplateApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsIoTFleetWiseStateTemplateApi IoTAutobahnControlPlaneCreateStateTemplate = new(
        "IoTAutobahnControlPlane.CreateStateTemplate");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneCreateStateTemplate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneCreateStateTemplate => onIoTAutobahnControlPlaneCreateStateTemplate(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneCreateStateTemplate, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneCreateStateTemplate) onIoTAutobahnControlPlaneCreateStateTemplate();
        else otherwise(Value);
    }
}
