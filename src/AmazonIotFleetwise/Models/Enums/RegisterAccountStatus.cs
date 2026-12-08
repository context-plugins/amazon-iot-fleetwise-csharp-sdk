using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The status of registering your Amazon Web Services account, IAM role, and Timestream resources.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RegisterAccountStatus>))]
public sealed class RegisterAccountStatus : OpenStringEnum<RegisterAccountStatus>
{
    private RegisterAccountStatus(string value) : base(value)
    {
    }

    public static readonly RegisterAccountStatus RegistrationPending = new("REGISTRATION_PENDING");

    public static readonly RegisterAccountStatus RegistrationSuccess = new("REGISTRATION_SUCCESS");

    public static readonly RegisterAccountStatus RegistrationFailure = new("REGISTRATION_FAILURE");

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
