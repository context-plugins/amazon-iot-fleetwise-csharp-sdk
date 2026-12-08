using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// Whether to store collected data after a vehicle lost a connection with the cloud. After a connection is re-established, the data is automatically forwarded to Amazon Web Services IoT FleetWise.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpoolingModeGetCampaignResponse>))]
public sealed class SpoolingModeGetCampaignResponse : OpenStringEnum<SpoolingModeGetCampaignResponse>
{
    private SpoolingModeGetCampaignResponse(string value) : base(value)
    {
    }

    public static readonly SpoolingModeGetCampaignResponse Off = new("OFF");

    public static readonly SpoolingModeGetCampaignResponse ToDisk = new("TO_DISK");

    public TResult Match<TResult>(Func<TResult> onOff, Func<TResult> onToDisk, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == ToDisk => onToDisk(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onToDisk, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == ToDisk) onToDisk();
        else otherwise(Value);
    }
}
