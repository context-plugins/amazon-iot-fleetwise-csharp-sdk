using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The type of encryption. Set to KMS_BASED_ENCRYPTION to use an KMS key that you own and manage. Set to FLEETWISE_DEFAULT_ENCRYPTION to use an Amazon Web Services managed key that is owned by the Amazon Web Services IoT FleetWise service account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionTypePutEncryptionConfigurationResponse>))]
public sealed class EncryptionTypePutEncryptionConfigurationResponse : OpenStringEnum<EncryptionTypePutEncryptionConfigurationResponse>
{
    private EncryptionTypePutEncryptionConfigurationResponse(string value) : base(value)
    {
    }

    public static readonly EncryptionTypePutEncryptionConfigurationResponse KmsBasedEncryption = new(
        "KMS_BASED_ENCRYPTION");

    public static readonly EncryptionTypePutEncryptionConfigurationResponse FleetwiseDefaultEncryption = new(
        "FLEETWISE_DEFAULT_ENCRYPTION");

    public TResult Match<TResult>(Func<TResult> onKmsBasedEncryption,
        Func<TResult> onFleetwiseDefaultEncryption,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KmsBasedEncryption => onKmsBasedEncryption(),
            _ when this == FleetwiseDefaultEncryption => onFleetwiseDefaultEncryption(),
            _ => otherwise(Value)
        };

    public void Match(Action onKmsBasedEncryption, Action onFleetwiseDefaultEncryption, Action<string> otherwise)
    {
        if (this == KmsBasedEncryption) onKmsBasedEncryption();
        else if (this == FleetwiseDefaultEncryption) onFleetwiseDefaultEncryption();
        else otherwise(Value);
    }
}
