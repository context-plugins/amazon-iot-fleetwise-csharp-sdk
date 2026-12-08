using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the ListModelManifests operation.
/// </summary>
public sealed record ListModelManifestsOperationRequest
{
    public required XAmzTargetListModelManifests XAmzTarget { get; init; }
}
