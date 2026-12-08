using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the CreateVehicle operation.
/// </summary>
public sealed record CreateVehicleOperationRequest
{
    public required XAmzTargetCreateVehicle XAmzTarget { get; init; }
}
