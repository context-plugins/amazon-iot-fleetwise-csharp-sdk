using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the ListVehiclesInFleet operation.
/// </summary>
public sealed record ListVehiclesInFleetOperationRequest
{
    public required XAmzTargetListVehiclesInFleet XAmzTarget { get; init; }
}
