using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.StateTemplate;

/// <summary>
/// The inputs of the CreateStateTemplate operation.
/// </summary>
public sealed record CreateStateTemplateOperationRequest
{
    public required XAmzTargetAwsIoTFleetWiseStateTemplateApi XAmzTarget { get; init; }
}
