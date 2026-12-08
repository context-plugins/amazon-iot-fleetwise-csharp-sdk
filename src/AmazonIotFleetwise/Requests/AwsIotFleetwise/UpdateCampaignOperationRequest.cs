using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the UpdateCampaign operation.
/// </summary>
public sealed record UpdateCampaignOperationRequest
{
    public required XAmzTargetUpdateCampaign XAmzTarget { get; init; }
}
