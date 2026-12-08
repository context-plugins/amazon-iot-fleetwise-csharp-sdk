using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the AssociateVehicleFleet operation.
/// </summary>
public sealed record AssociateVehicleFleetOperationRequest
{
    public required XAmzTargetAssociateVehicleFleet XAmzTarget { get; init; }
}
