using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetCampaign>))]
public sealed class XAmzTargetGetCampaign : OpenStringEnum<XAmzTargetGetCampaign>
{
    private XAmzTargetGetCampaign(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetCampaign IoTAutobahnControlPlaneGetCampaign = new(
        "IoTAutobahnControlPlane.GetCampaign");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneGetCampaign,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneGetCampaign => onIoTAutobahnControlPlaneGetCampaign(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneGetCampaign, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneGetCampaign) onIoTAutobahnControlPlaneGetCampaign();
        else otherwise(Value);
    }
}
