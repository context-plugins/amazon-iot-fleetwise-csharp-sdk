using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The status of a campaign, which can be one of the following: CREATED - The campaign exists but is not yet approved. READY - The campaign is approved but has not been deployed to the vehicle. Data has not arrived at the vehicle yet. HEALTHY - The campaign is deployed to the vehicle. SUSPENDED - The campaign is suspended and data collection is paused. DELETING - The campaign is being removed from the vehicle. READY_FOR_CHECKIN - The campaign is approved and waiting for vehicle check-in before deployment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVehicleStatus>))]
public sealed class StatusVehicleStatus : OpenStringEnum<StatusVehicleStatus>
{
    private StatusVehicleStatus(string value) : base(value)
    {
    }

    public static readonly StatusVehicleStatus Created = new("CREATED");

    public static readonly StatusVehicleStatus Ready = new("READY");

    public static readonly StatusVehicleStatus Healthy = new("HEALTHY");

    public static readonly StatusVehicleStatus Suspended = new("SUSPENDED");

    public static readonly StatusVehicleStatus Deleting = new("DELETING");

    public static readonly StatusVehicleStatus ReadyForCheckin = new("READY_FOR_CHECKIN");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onReady,
        Func<TResult> onHealthy,
        Func<TResult> onSuspended,
        Func<TResult> onDeleting,
        Func<TResult> onReadyForCheckin,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Ready => onReady(),
            _ when this == Healthy => onHealthy(),
            _ when this == Suspended => onSuspended(),
            _ when this == Deleting => onDeleting(),
            _ when this == ReadyForCheckin => onReadyForCheckin(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onReady,
        Action onHealthy,
        Action onSuspended,
        Action onDeleting,
        Action onReadyForCheckin,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Ready) onReady();
        else if (this == Healthy) onHealthy();
        else if (this == Suspended) onSuspended();
        else if (this == Deleting) onDeleting();
        else if (this == ReadyForCheckin) onReadyForCheckin();
        else otherwise(Value);
    }
}
