using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the DeleteFleet operation.
/// </summary>
public sealed record DeleteFleetOperationRequest
{
    public required XAmzTargetDeleteFleet XAmzTarget { get; init; }
}
