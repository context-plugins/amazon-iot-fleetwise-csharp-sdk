using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the CreateSignalCatalog operation.
/// </summary>
public sealed record CreateSignalCatalogOperationRequest
{
    public required XAmzTargetCreateSignalCatalog XAmzTarget { get; init; }
}
