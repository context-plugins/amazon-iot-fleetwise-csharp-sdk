using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the CreateFleet operation.
/// </summary>
public sealed record CreateFleetOperationRequest
{
    public required XAmzTargetCreateFleet XAmzTarget { get; init; }
}
