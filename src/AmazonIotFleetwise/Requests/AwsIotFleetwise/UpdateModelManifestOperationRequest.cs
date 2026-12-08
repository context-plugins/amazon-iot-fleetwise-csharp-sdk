using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the UpdateModelManifest operation.
/// </summary>
public sealed record UpdateModelManifestOperationRequest
{
    public required XAmzTargetUpdateModelManifest XAmzTarget { get; init; }
}
