using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the PutLoggingOptions operation.
/// </summary>
public sealed record PutLoggingOptionsOperationRequest
{
    public required XAmzTargetPutLoggingOptions XAmzTarget { get; init; }
}
