using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the GetSignalCatalog operation.
/// </summary>
public sealed record GetSignalCatalogOperationRequest
{
    public required XAmzTargetGetSignalCatalog XAmzTarget { get; init; }
}
