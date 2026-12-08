using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the GetModelManifest operation.
/// </summary>
public sealed record GetModelManifestOperationRequest
{
    public required XAmzTargetGetModelManifest XAmzTarget { get; init; }
}
