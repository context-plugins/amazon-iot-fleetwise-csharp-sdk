using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the DeleteCampaign operation.
/// </summary>
public sealed record DeleteCampaignOperationRequest
{
    public required XAmzTargetDeleteCampaign XAmzTarget { get; init; }
}
