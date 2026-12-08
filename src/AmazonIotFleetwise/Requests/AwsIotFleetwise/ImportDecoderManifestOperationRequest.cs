using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the ImportDecoderManifest operation.
/// </summary>
public sealed record ImportDecoderManifestOperationRequest
{
    public required XAmzTargetImportDecoderManifest XAmzTarget { get; init; }
}
