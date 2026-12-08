using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the BatchUpdateVehicle operation.
/// </summary>
public sealed record BatchUpdateVehicleOperationRequest
{
    public required XAmzTargetBatchUpdateVehicle XAmzTarget { get; init; }
}
