using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the GetRegisterAccountStatus operation.
/// </summary>
public sealed record GetRegisterAccountStatusRequest
{
    public required XAmzTargetGetRegisterAccountStatus XAmzTarget { get; init; }
}
