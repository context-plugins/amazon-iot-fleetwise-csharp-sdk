using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the GetFleet operation.
/// </summary>
public sealed record GetFleetOperationRequest
{
    public required XAmzTargetGetFleet XAmzTarget { get; init; }
}
