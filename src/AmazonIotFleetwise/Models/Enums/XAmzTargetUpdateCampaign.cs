using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateCampaign>))]
public sealed class XAmzTargetUpdateCampaign : OpenStringEnum<XAmzTargetUpdateCampaign>
{
    private XAmzTargetUpdateCampaign(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateCampaign IoTAutobahnControlPlaneUpdateCampaign = new(
        "IoTAutobahnControlPlane.UpdateCampaign");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneUpdateCampaign,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneUpdateCampaign => onIoTAutobahnControlPlaneUpdateCampaign(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneUpdateCampaign, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneUpdateCampaign) onIoTAutobahnControlPlaneUpdateCampaign();
        else otherwise(Value);
    }
}
