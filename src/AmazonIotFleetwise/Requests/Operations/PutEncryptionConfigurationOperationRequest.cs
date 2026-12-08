using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Requests.Operations;

/// <summary>
/// The inputs of the PutEncryptionConfiguration operation.
/// </summary>
public sealed record PutEncryptionConfigurationOperationRequest
{
    public required XAmzTargetPutEncryptionConfiguration XAmzTarget { get; init; }
}
