using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the DeleteDecoderManifest operation.
/// </summary>
public sealed record DeleteDecoderManifestOperationRequest
{
    public required XAmzTargetDeleteDecoderManifest XAmzTarget { get; init; }
}
