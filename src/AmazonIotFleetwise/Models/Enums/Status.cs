using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The state of a campaign. The status can be one of the following: CREATING - Amazon Web Services IoT FleetWise is processing your request to create the campaign. WAITING_FOR_APPROVAL - After a campaign is created, it enters the WAITING_FOR_APPROVAL state. To allow Amazon Web Services IoT FleetWise to deploy the campaign to the target vehicle or fleet, use the API operation to approve the campaign. RUNNING - The campaign is active. SUSPENDED - The campaign is suspended. To resume the campaign, use the API operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Creating = new("CREATING");

    public static readonly Status WaitingForApproval = new("WAITING_FOR_APPROVAL");

    public static readonly Status Running = new("RUNNING");

    public static readonly Status Suspended = new("SUSPENDED");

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
