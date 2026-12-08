using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the CreateCampaign operation.
/// </summary>
public sealed record CreateCampaignOperationRequest
{
    public required XAmzTargetCreateCampaign XAmzTarget { get; init; }
}
