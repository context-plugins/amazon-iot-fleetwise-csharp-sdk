using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the DeleteSignalCatalog operation.
/// </summary>
public sealed record DeleteSignalCatalogOperationRequest
{
    public required XAmzTargetDeleteSignalCatalog XAmzTarget { get; init; }
}
