using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateCampaign>))]
public sealed class XAmzTargetCreateCampaign : OpenStringEnum<XAmzTargetCreateCampaign>
{
    private XAmzTargetCreateCampaign(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateCampaign IoTAutobahnControlPlaneCreateCampaign = new(
        "IoTAutobahnControlPlane.CreateCampaign");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneCreateCampaign,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneCreateCampaign => onIoTAutobahnControlPlaneCreateCampaign(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneCreateCampaign, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneCreateCampaign) onIoTAutobahnControlPlaneCreateCampaign();
        else otherwise(Value);
    }
}
