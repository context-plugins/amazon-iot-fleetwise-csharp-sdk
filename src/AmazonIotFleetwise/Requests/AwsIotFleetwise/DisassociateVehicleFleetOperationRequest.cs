using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the DisassociateVehicleFleet operation.
/// </summary>
public sealed record DisassociateVehicleFleetOperationRequest
{
    public required XAmzTargetDisassociateVehicleFleet XAmzTarget { get; init; }
}
