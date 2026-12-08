using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the UpdateSignalCatalog operation.
/// </summary>
public sealed record UpdateSignalCatalogOperationRequest
{
    public required XAmzTargetUpdateSignalCatalog XAmzTarget { get; init; }
}
