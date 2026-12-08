using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.StateTemplate;

/// <summary>
/// The inputs of the ListStateTemplates operation.
/// </summary>
public sealed record ListStateTemplatesOperationRequest
{
    public required XAmzTargetListStateTemplates XAmzTarget { get; init; }
}
