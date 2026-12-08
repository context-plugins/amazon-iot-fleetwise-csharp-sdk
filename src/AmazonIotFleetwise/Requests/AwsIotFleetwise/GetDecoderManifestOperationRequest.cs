using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the GetDecoderManifest operation.
/// </summary>
public sealed record GetDecoderManifestOperationRequest
{
    public required XAmzTargetGetDecoderManifest XAmzTarget { get; init; }
}
