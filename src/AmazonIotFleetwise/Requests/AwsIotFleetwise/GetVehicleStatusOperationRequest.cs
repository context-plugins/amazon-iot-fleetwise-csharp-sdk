using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the GetVehicleStatus operation.
/// </summary>
public sealed record GetVehicleStatusOperationRequest
{
    public required XAmzTargetGetVehicleStatus XAmzTarget { get; init; }
}
