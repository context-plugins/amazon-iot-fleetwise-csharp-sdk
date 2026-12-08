using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the UpdateFleet operation.
/// </summary>
public sealed record UpdateFleetOperationRequest
{
    public required XAmzTargetUpdateFleet XAmzTarget { get; init; }
}
