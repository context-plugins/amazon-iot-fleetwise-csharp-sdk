using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The state of a campaign. The status can be one of: CREATING - Amazon Web Services IoT FleetWise is processing your request to create the campaign. WAITING_FOR_APPROVAL - After you create a campaign, it enters this state. Use the API operation to approve the campaign for deployment to the target vehicle or fleet. RUNNING - The campaign is active. SUSPENDED - The campaign is suspended. To resume the campaign, use the API operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdateCampaignResponse>))]
public sealed class StatusUpdateCampaignResponse : OpenStringEnum<StatusUpdateCampaignResponse>
{
    private StatusUpdateCampaignResponse(string value) : base(value)
    {
    }

    public static readonly StatusUpdateCampaignResponse Creating = new("CREATING");

    public static readonly StatusUpdateCampaignResponse WaitingForApproval = new("WAITING_FOR_APPROVAL");

    public static readonly StatusUpdateCampaignResponse Running = new("RUNNING");

    public static readonly StatusUpdateCampaignResponse Suspended = new("SUSPENDED");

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
