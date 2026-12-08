using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the ListCampaigns operation.
/// </summary>
public sealed record ListCampaignsOperationRequest
{
    public required XAmzTargetListCampaigns XAmzTarget { get; init; }
}
