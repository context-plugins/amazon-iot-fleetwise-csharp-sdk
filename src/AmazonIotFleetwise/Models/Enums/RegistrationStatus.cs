using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The status of registering your Amazon Timestream resources. The status can be one of REGISTRATION_SUCCESS, REGISTRATION_PENDING, REGISTRATION_FAILURE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RegistrationStatus>))]
public sealed class RegistrationStatus : OpenStringEnum<RegistrationStatus>
{
    private RegistrationStatus(string value) : base(value)
    {
    }

    public static readonly RegistrationStatus RegistrationPending = new("REGISTRATION_PENDING");

    public static readonly RegistrationStatus RegistrationSuccess = new("REGISTRATION_SUCCESS");

    public static readonly RegistrationStatus RegistrationFailure = new("REGISTRATION_FAILURE");

    public TResult Match<TResult>(Func<TResult> onRegistrationPending,
        Func<TResult> onRegistrationSuccess,
        Func<TResult> onRegistrationFailure,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RegistrationPending => onRegistrationPending(),
            _ when this == RegistrationSuccess => onRegistrationSuccess(),
            _ when this == RegistrationFailure => onRegistrationFailure(),
            _ => otherwise(Value)
        };

    public void Match(Action onRegistrationPending,
        Action onRegistrationSuccess,
        Action onRegistrationFailure,
        Action<string> otherwise)
    {
        if (this == RegistrationPending) onRegistrationPending();
        else if (this == RegistrationSuccess) onRegistrationSuccess();
        else if (this == RegistrationFailure) onRegistrationFailure();
        else otherwise(Value);
    }
}
