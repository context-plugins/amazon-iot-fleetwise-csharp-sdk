using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the DeleteModelManifest operation.
/// </summary>
public sealed record DeleteModelManifestOperationRequest
{
    public required XAmzTargetDeleteModelManifest XAmzTarget { get; init; }
}
