using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The state of the campaign. The status can be one of: CREATING, WAITING_FOR_APPROVAL, RUNNING, and SUSPENDED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetCampaignResponse>))]
public sealed class StatusGetCampaignResponse : OpenStringEnum<StatusGetCampaignResponse>
{
    private StatusGetCampaignResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetCampaignResponse Creating = new("CREATING");

    public static readonly StatusGetCampaignResponse WaitingForApproval = new("WAITING_FOR_APPROVAL");

    public static readonly StatusGetCampaignResponse Running = new("RUNNING");

    public static readonly StatusGetCampaignResponse Suspended = new("SUSPENDED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onWaitingForApproval,
        Func<TResult> onRunning,
        Func<TResult> onSuspended,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == WaitingForApproval => onWaitingForApproval(),
            _ when this == Running => onRunning(),
            _ when this == Suspended => onSuspended(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onWaitingForApproval,
        Action onRunning,
        Action onSuspended,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == WaitingForApproval) onWaitingForApproval();
        else if (this == Running) onRunning();
        else if (this == Suspended) onSuspended();
        else otherwise(Value);
    }
}
