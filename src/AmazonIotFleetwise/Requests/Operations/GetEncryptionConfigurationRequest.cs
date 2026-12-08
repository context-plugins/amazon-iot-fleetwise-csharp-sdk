using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.Operations;

/// <summary>
/// The inputs of the GetEncryptionConfiguration operation.
/// </summary>
public sealed record GetEncryptionConfigurationRequest
{
    public required XAmzTargetAwsIoTFleetWiseOperationsApi XAmzTarget { get; init; }
}
