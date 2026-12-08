using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the ListSignalCatalogNodes operation.
/// </summary>
public sealed record ListSignalCatalogNodesOperationRequest
{
    public required XAmzTargetListSignalCatalogNodes XAmzTarget { get; init; }
}
