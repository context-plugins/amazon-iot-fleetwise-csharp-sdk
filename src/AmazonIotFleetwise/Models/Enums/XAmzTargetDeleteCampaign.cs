using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteCampaign>))]
public sealed class XAmzTargetDeleteCampaign : OpenStringEnum<XAmzTargetDeleteCampaign>
{
    private XAmzTargetDeleteCampaign(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteCampaign IoTAutobahnControlPlaneDeleteCampaign = new(
        "IoTAutobahnControlPlane.DeleteCampaign");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneDeleteCampaign,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneDeleteCampaign => onIoTAutobahnControlPlaneDeleteCampaign(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneDeleteCampaign, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneDeleteCampaign) onIoTAutobahnControlPlaneDeleteCampaign();
        else otherwise(Value);
    }
}
