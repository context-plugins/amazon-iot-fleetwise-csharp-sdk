using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.StateTemplate;

/// <summary>
/// The inputs of the GetStateTemplate operation.
/// </summary>
public sealed record GetStateTemplateOperationRequest
{
    public required XAmzTargetGetStateTemplate XAmzTarget { get; init; }
}
