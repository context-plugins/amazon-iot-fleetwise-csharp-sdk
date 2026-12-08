using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the ListSignalCatalogs operation.
/// </summary>
public sealed record ListSignalCatalogsOperationRequest
{
    public required XAmzTargetListSignalCatalogs XAmzTarget { get; init; }
}
