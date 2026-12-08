using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the CreateDecoderManifest operation.
/// </summary>
public sealed record CreateDecoderManifestOperationRequest
{
    public required XAmzTargetCreateDecoderManifest XAmzTarget { get; init; }
}
