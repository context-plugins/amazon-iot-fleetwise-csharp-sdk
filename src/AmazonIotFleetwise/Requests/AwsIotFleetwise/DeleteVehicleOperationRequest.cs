using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the DeleteVehicle operation.
/// </summary>
public sealed record DeleteVehicleOperationRequest
{
    public required XAmzTargetDeleteVehicle XAmzTarget { get; init; }
}
