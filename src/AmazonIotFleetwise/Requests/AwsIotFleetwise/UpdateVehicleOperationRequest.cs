using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the UpdateVehicle operation.
/// </summary>
public sealed record UpdateVehicleOperationRequest
{
    public required XAmzTargetUpdateVehicle XAmzTarget { get; init; }
}
