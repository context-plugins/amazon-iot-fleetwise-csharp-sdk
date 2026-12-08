using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the CreateModelManifest operation.
/// </summary>
public sealed record CreateModelManifestOperationRequest
{
    public required XAmzTargetCreateModelManifest XAmzTarget { get; init; }
}
