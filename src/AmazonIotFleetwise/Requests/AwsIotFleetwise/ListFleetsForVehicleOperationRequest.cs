using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the ListFleetsForVehicle operation.
/// </summary>
public sealed record ListFleetsForVehicleOperationRequest
{
    public required XAmzTargetListFleetsForVehicle XAmzTarget { get; init; }
}
