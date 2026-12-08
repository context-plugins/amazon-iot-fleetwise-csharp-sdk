using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.AwsIotFleetwise;

/// <summary>
/// The inputs of the RegisterAccount operation.
/// </summary>
public sealed record RegisterAccountOperationRequest
{
    public required XAmzTargetRegisterAccount XAmzTarget { get; init; }
}
