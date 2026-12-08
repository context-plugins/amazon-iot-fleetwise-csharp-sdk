using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListCampaigns>))]
public sealed class XAmzTargetListCampaigns : OpenStringEnum<XAmzTargetListCampaigns>
{
    private XAmzTargetListCampaigns(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListCampaigns IoTAutobahnControlPlaneListCampaigns = new(
        "IoTAutobahnControlPlane.ListCampaigns");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneListCampaigns,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneListCampaigns => onIoTAutobahnControlPlaneListCampaigns(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneListCampaigns, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneListCampaigns) onIoTAutobahnControlPlaneListCampaigns();
        else otherwise(Value);
    }
}
