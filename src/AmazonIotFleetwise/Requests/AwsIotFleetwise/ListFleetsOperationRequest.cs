using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the ListFleets operation.
/// </summary>
public sealed record ListFleetsOperationRequest
{
    public required XAmzTargetListFleets XAmzTarget { get; init; }
}
