using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the ImportSignalCatalog operation.
/// </summary>
public sealed record ImportSignalCatalogOperationRequest
{
    public required XAmzTargetImportSignalCatalog XAmzTarget { get; init; }
}
