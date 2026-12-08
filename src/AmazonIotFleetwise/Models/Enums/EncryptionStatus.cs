using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The encryption status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionStatus>))]
public sealed class EncryptionStatus : OpenStringEnum<EncryptionStatus>
{
    private EncryptionStatus(string value) : base(value)
    {
    }

    public static readonly EncryptionStatus Pending = new("PENDING");

    public static readonly EncryptionStatus Success = new("SUCCESS");

    public static readonly EncryptionStatus Failure = new("FAILURE");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onSuccess,
        Func<TResult> onFailure,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Success => onSuccess(),
            _ when this == Failure => onFailure(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onSuccess, Action onFailure, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Success) onSuccess();
        else if (this == Failure) onFailure();
        else otherwise(Value);
    }
}
