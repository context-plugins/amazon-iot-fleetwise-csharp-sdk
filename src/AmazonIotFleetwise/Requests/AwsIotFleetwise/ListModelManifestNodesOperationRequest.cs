using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the ListModelManifestNodes operation.
/// </summary>
public sealed record ListModelManifestNodesOperationRequest
{
    public required XAmzTargetListModelManifestNodes XAmzTarget { get; init; }
}
