using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the ListDecoderManifestNetworkInterfaces operation.
/// </summary>
public sealed record ListDecoderManifestNetworkInterfacesOperationRequest
{
    public required XAmzTargetListDecoderManifestNetworkInterfaces XAmzTarget { get; init; }
}
