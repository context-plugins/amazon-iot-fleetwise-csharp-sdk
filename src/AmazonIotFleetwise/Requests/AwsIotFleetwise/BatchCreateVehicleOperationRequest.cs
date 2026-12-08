using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the BatchCreateVehicle operation.
/// </summary>
public sealed record BatchCreateVehicleOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
