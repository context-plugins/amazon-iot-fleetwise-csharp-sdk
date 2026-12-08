using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// Option for a vehicle to send diagnostic trouble codes to Amazon Web Services IoT FleetWise.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DiagnosticsModeGetCampaignResponse>))]
public sealed class DiagnosticsModeGetCampaignResponse : OpenStringEnum<DiagnosticsModeGetCampaignResponse>
{
    private DiagnosticsModeGetCampaignResponse(string value) : base(value)
    {
    }

    public static readonly DiagnosticsModeGetCampaignResponse Off = new("OFF");

    public static readonly DiagnosticsModeGetCampaignResponse SendActiveDtcs = new("SEND_ACTIVE_DTCS");

    public TResult Match<TResult>(Func<TResult> onOff,
        Func<TResult> onSendActiveDtcs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == SendActiveDtcs => onSendActiveDtcs(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onSendActiveDtcs, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == SendActiveDtcs) onSendActiveDtcs();
        else otherwise(Value);
    }
}
