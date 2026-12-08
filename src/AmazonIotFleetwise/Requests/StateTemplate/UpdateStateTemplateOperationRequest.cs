using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.StateTemplate;

/// <summary>
/// The inputs of the UpdateStateTemplate operation.
/// </summary>
public sealed record UpdateStateTemplateOperationRequest
{
    public required XAmzTargetUpdateStateTemplate XAmzTarget { get; init; }
}
