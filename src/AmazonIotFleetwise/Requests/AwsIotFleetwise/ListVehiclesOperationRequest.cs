using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the ListVehicles operation.
/// </summary>
public sealed record ListVehiclesOperationRequest
{
    public required XAmzTargetListVehicles XAmzTarget { get; init; }
}
