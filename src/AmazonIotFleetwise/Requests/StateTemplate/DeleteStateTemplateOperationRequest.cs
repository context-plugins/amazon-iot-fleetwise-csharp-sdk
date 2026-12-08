using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.StateTemplate;

/// <summary>
/// The inputs of the DeleteStateTemplate operation.
/// </summary>
public sealed record DeleteStateTemplateOperationRequest
{
    public required XAmzTargetDeleteStateTemplate XAmzTarget { get; init; }
}
