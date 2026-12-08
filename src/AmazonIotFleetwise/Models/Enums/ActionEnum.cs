using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// Specifies how to update a campaign. The action can be one of the following: APPROVE - To approve delivering a data collection scheme to vehicles. SUSPEND - To suspend collecting signal data. The campaign is deleted from vehicles and all vehicles in the suspended campaign will stop sending data. RESUME - To reactivate the SUSPEND campaign. The campaign is redeployed to all vehicles and the vehicles will resume sending data. UPDATE - To update a campaign.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionEnum>))]
public sealed class ActionEnum : OpenStringEnum<ActionEnum>
{
    private ActionEnum(string value) : base(value)
    {
    }

    public static readonly ActionEnum Approve = new("APPROVE");

    public static readonly ActionEnum Suspend = new("SUSPEND");

    public static readonly ActionEnum Resume = new("RESUME");

    public static readonly ActionEnum Update = new("UPDATE");

    public TResult Match<TResult>(Func<TResult> onApprove,
        Func<TResult> onSuspend,
        Func<TResult> onResume,
        Func<TResult> onUpdate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Approve => onApprove(),
            _ when this == Suspend => onSuspend(),
            _ when this == Resume => onResume(),
            _ when this == Update => onUpdate(),
            _ => otherwise(Value)
        };

    public void Match(Action onApprove, Action onSuspend, Action onResume, Action onUpdate, Action<string> otherwise)
    {
        if (this == Approve) onApprove();
        else if (this == Suspend) onSuspend();
        else if (this == Resume) onResume();
        else if (this == Update) onUpdate();
        else otherwise(Value);
    }
}
