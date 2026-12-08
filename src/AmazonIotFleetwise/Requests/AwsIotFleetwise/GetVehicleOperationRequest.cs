using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the GetVehicle operation.
/// </summary>
public sealed record GetVehicleOperationRequest
{
    public required XAmzTargetGetVehicle XAmzTarget { get; init; }
}
