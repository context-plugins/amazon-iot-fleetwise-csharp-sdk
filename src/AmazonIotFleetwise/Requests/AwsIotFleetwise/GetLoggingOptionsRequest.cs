using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the GetLoggingOptions operation.
/// </summary>
public sealed record GetLoggingOptionsRequest
{
    public required XAmzTargetGetLoggingOptions XAmzTarget { get; init; }
}
