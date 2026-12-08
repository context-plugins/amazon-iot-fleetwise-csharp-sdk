using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the UpdateDecoderManifest operation.
/// </summary>
public sealed record UpdateDecoderManifestOperationRequest
{
    public required XAmzTargetUpdateDecoderManifest XAmzTarget { get; init; }
}
