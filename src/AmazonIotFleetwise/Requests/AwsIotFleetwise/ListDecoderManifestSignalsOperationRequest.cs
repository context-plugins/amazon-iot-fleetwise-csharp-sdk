using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the ListDecoderManifestSignals operation.
/// </summary>
public sealed record ListDecoderManifestSignalsOperationRequest
{
    public required XAmzTargetListDecoderManifestSignals XAmzTarget { get; init; }
}
