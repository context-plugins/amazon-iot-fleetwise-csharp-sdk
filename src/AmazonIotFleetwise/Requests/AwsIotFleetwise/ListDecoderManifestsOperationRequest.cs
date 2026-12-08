using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the ListDecoderManifests operation.
/// </summary>
public sealed record ListDecoderManifestsOperationRequest
{
    public required XAmzTargetListDecoderManifests XAmzTarget { get; init; }
}
