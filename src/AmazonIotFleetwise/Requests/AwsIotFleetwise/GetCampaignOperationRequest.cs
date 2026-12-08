using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the GetCampaign operation.
/// </summary>
public sealed record GetCampaignOperationRequest
{
    public required XAmzTargetGetCampaign XAmzTarget { get; init; }
}
