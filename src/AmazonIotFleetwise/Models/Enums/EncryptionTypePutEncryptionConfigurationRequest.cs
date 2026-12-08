using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The type of encryption. Choose KMS_BASED_ENCRYPTION to use a KMS key or FLEETWISE_DEFAULT_ENCRYPTION to use an Amazon Web Services managed key.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionTypePutEncryptionConfigurationRequest>))]
public sealed class EncryptionTypePutEncryptionConfigurationRequest : OpenStringEnum<EncryptionTypePutEncryptionConfigurationRequest>
{
    private EncryptionTypePutEncryptionConfigurationRequest(string value) : base(value)
    {
    }

    public static readonly EncryptionTypePutEncryptionConfigurationRequest KmsBasedEncryption = new(
        "KMS_BASED_ENCRYPTION");

    public static readonly EncryptionTypePutEncryptionConfigurationRequest FleetwiseDefaultEncryption = new(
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
